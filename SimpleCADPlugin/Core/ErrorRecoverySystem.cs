using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SimpleCADPlugin.Core
{
    /// <summary>
    /// Sistema de recuperación de errores siguiendo el patrón del informe
    /// </summary>
    public class ErrorRecoverySystem
    {
        private readonly Dictionary<string, int> _failureCount = new();
        private readonly Dictionary<string, Func<Task<CadFunctionResult>>> _alternativeStrategies = new();
        private readonly Dictionary<string, DateTime> _lastFailureTime = new();

        public int MaxRetries { get; set; } = 3;
        public TimeSpan CircuitBreakerTimeout { get; set; } = TimeSpan.FromMinutes(5);

        public async Task<CadFunctionResult> ExecuteWithRecoveryAsync(
            Func<Task<CadFunctionResult>> operation,
            string operationName,
            Dictionary<string, object>? parameters = null)
        {
            var attempts = 0;
            Exception? lastException = null;

            System.Diagnostics.Debug.WriteLine($"[ERROR-RECOVERY] Starting {operationName}");

            while (attempts < MaxRetries)
            {
                try
                {
                    // Verificar circuit breaker
                    if (IsCircuitOpen(operationName))
                    {
                        return CadFunctionResult.CreateError(
                            $"Circuit breaker open for {operationName}. Too many recent failures.");
                    }

                    var result = await operation();
                    
                    if (result.Success)
                    {
                        // Reset failure count on success
                        _failureCount.Remove(operationName);
                        System.Diagnostics.Debug.WriteLine($"[ERROR-RECOVERY] {operationName} succeeded on attempt {attempts + 1}");
                        return result;
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"[ERROR-RECOVERY] {operationName} failed: {result.Message}");
                        RecordFailure(operationName);
                        
                        // If not the last attempt, try again
                        if (attempts < MaxRetries - 1)
                        {
                            attempts++;
                            await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempts))); // Exponential backoff
                            continue;
                        }
                        
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    lastException = ex;
                    attempts++;
                    RecordFailure(operationName);
                    
                    System.Diagnostics.Debug.WriteLine($"[ERROR-RECOVERY] Exception in {operationName} (attempt {attempts}): {ex.Message}");

                    // Try alternative strategy before final failure
                    if (attempts == MaxRetries - 1 && _alternativeStrategies.TryGetValue(operationName, out var alternative))
                    {
                        System.Diagnostics.Debug.WriteLine($"[ERROR-RECOVERY] Trying alternative strategy for {operationName}");
                        try
                        {
                            var alternativeResult = await alternative();
                            if (alternativeResult.Success)
                            {
                                alternativeResult.Message += " (via alternative strategy)";
                                return alternativeResult;
                            }
                        }
                        catch (System.Exception altEx)
                        {
                            System.Diagnostics.Debug.WriteLine($"[ERROR-RECOVERY] Alternative strategy also failed: {altEx.Message}");
                        }
                    }

                    if (attempts < MaxRetries)
                    {
                        await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempts))); // Exponential backoff
                    }
                }
            }

            // All attempts failed
            var errorMessage = $"Operation {operationName} failed after {MaxRetries} attempts";
            if (lastException != null)
            {
                errorMessage += $". Last error: {lastException.Message}";
            }

            System.Diagnostics.Debug.WriteLine($"[ERROR-RECOVERY] {errorMessage}");
            return CadFunctionResult.CreateError(errorMessage, lastException);
        }

        public void RegisterAlternativeStrategy(string operationName, Func<Task<CadFunctionResult>> alternativeStrategy)
        {
            _alternativeStrategies[operationName] = alternativeStrategy;
            System.Diagnostics.Debug.WriteLine($"[ERROR-RECOVERY] Alternative strategy registered for {operationName}");
        }

        public CadFunctionResult GetDegradedResult(string operationName, string reason = "")
        {
            var message = $"Degraded mode for {operationName}";
            if (!string.IsNullOrEmpty(reason))
            {
                message += $": {reason}";
            }

            System.Diagnostics.Debug.WriteLine($"[ERROR-RECOVERY] {message}");
            
            return new CadFunctionResult
            {
                Success = true,
                Message = message,
                RequiresAdjustment = true,
                SuggestedAction = "Manual intervention may be required"
            };
        }

        private void RecordFailure(string operationName)
        {
            _failureCount[operationName] = _failureCount.GetValueOrDefault(operationName, 0) + 1;
            _lastFailureTime[operationName] = DateTime.Now;
        }

        private bool IsCircuitOpen(string operationName)
        {
            if (!_failureCount.TryGetValue(operationName, out var failures) || failures < 5)
            {
                return false;
            }

            if (_lastFailureTime.TryGetValue(operationName, out var lastFailure))
            {
                return DateTime.Now - lastFailure < CircuitBreakerTimeout;
            }

            return false;
        }

        public void ResetCircuitBreaker(string operationName)
        {
            _failureCount.Remove(operationName);
            _lastFailureTime.Remove(operationName);
            System.Diagnostics.Debug.WriteLine($"[ERROR-RECOVERY] Circuit breaker reset for {operationName}");
        }

        public Dictionary<string, int> GetFailureStats()
        {
            return new Dictionary<string, int>(_failureCount);
        }
    }

    /// <summary>
    /// Exception específica del agente
    /// </summary>
    public class AgentException : System.Exception
    {
        public bool CanRetry { get; }
        public string? SuggestedAction { get; }

        public AgentException(string message, bool canRetry = false, string? suggestedAction = null) 
            : base(message)
        {
            CanRetry = canRetry;
            SuggestedAction = suggestedAction;
        }

        public AgentException(string message, System.Exception innerException, bool canRetry = false) 
            : base(message, innerException)
        {
            CanRetry = canRetry;
        }
    }
}
