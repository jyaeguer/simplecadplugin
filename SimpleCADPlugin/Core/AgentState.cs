using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Autodesk.AutoCAD.DatabaseServices;

namespace SimpleCADPlugin.Core
{
    /// <summary>
    /// Estado del agente siguiendo patrón ReAct del informe
    /// </summary>
    public class AgentState
    {
        // Memoria a corto plazo (contexto inmediato)
        private readonly List<ConversationTurn> _shortTermMemory = new();
        
        // Memoria de trabajo (estado actual del dibujo)
        private readonly Dictionary<string, object> _workingMemory = new();
        
        // Entidades creadas en la sesión actual
        private readonly List<ObjectId> _createdEntities = new();
        
        // Historial de acciones realizadas
        private readonly List<ActionRecord> _actionHistory = new();
        
        // Memoria de thinking para contexto enriquecido (nuevo)
        private readonly Dictionary<string, string> _thinkingHistory = new();

        public int MaxShortTermSize { get; set; } = 10;
        public DateTime SessionStart { get; } = DateTime.Now;

        public void AddConversationTurn(string userMessage, string agentResponse, List<CadFunctionResult>? functionResults = null)
        {
            var turn = new ConversationTurn
            {
                Timestamp = DateTime.Now,
                UserMessage = userMessage,
                AgentResponse = agentResponse,
                FunctionResults = functionResults ?? new()
            };

            _shortTermMemory.Add(turn);

            // Comprimir si excede límites
            if (_shortTermMemory.Count > MaxShortTermSize)
            {
                CompressOldestMemories();
            }
        }

        public void UpdateWorkingMemory(string key, object value)
        {
            _workingMemory[key] = value;
            System.Diagnostics.Debug.WriteLine($"[AGENT-STATE] WorkingMemory updated: {key} = {value}");
        }

        public T? GetWorkingMemory<T>(string key)
        {
            if (_workingMemory.TryGetValue(key, out var value) && value is T typedValue)
            {
                return typedValue;
            }
            return default;
        }

        public void RecordAction(string actionName, CadFunctionResult result)
        {
            var action = new ActionRecord
            {
                Timestamp = DateTime.Now,
                ActionName = actionName,
                Success = result.Success,
                Message = result.Message,
                EntityId = result.EntityId
            };

            _actionHistory.Add(action);

            if (result.EntityId.HasValue && result.EntityId.Value.IsValid)
            {
                _createdEntities.Add(result.EntityId.Value);
            }

            System.Diagnostics.Debug.WriteLine($"[AGENT-STATE] Action recorded: {action}");
        }

        public string GetCurrentContext()
        {
            var context = new
            {
                SessionDuration = DateTime.Now - SessionStart,
                EntitiesCreated = _createdEntities.Count,
                ActionsPerformed = _actionHistory.Count,
                RecentActions = _actionHistory.TakeLast(3).Select(a => new { a.ActionName, a.Success, a.Message }),
                WorkingMemoryKeys = _workingMemory.Keys.ToList(),
                LastUserMessage = _shortTermMemory.LastOrDefault()?.UserMessage
            };

            return JsonSerializer.Serialize(context, new JsonSerializerOptions { WriteIndented = true });
        }

        public List<ConversationTurn> GetRecentConversation(int count = 5)
        {
            return _shortTermMemory.TakeLast(count).ToList();
        }

        public List<ActionRecord> GetRecentActions(int count = 5)
        {
            return _actionHistory.TakeLast(count).ToList();
        }

        public int GetSuccessfulActionsCount()
        {
            return _actionHistory.Count(a => a.Success);
        }

        public double GetSuccessRate()
        {
            if (_actionHistory.Count == 0) return 0.0;
            return (double)GetSuccessfulActionsCount() / _actionHistory.Count;
        }

        public void ClearSession()
        {
            _shortTermMemory.Clear();
            _workingMemory.Clear();
            _createdEntities.Clear();
            _actionHistory.Clear();
            _thinkingHistory.Clear();
            System.Diagnostics.Debug.WriteLine("[AGENT-STATE] Session cleared");
        }

        /// <summary>
        /// Registra thinking content para contexto futuro
        /// </summary>
        public void RecordThinking(string command, string thinking)
        {
            _thinkingHistory[command] = thinking;
            System.Diagnostics.Debug.WriteLine($"[AGENT-STATE] Thinking recorded for: {command.Substring(0, Math.Min(50, command.Length))}");
        }

        /// <summary>
        /// Obtiene thinking previo para comandos similares
        /// </summary>
        public string? GetRelatedThinking(string command)
        {
            var related = _thinkingHistory.FirstOrDefault(kvp => 
                command.ToLower().Contains(kvp.Key.ToLower()) || 
                kvp.Key.ToLower().Contains(command.ToLower()));
            
            return related.Value;
        }

        private void CompressOldestMemories()
        {
            // Comprimir las primeras memorias más antiguas en un resumen
            var oldMemories = _shortTermMemory.Take(MaxShortTermSize / 2).ToList();
            var summary = $"Session summary: {oldMemories.Count} interactions, " +
                         $"{oldMemories.Count(t => t.FunctionResults.Any(r => r.Success))} successful actions";

            // Remover memorias antigas y agregar resumen
            _shortTermMemory.RemoveRange(0, oldMemories.Count);
            UpdateWorkingMemory("session_summary", summary);

            System.Diagnostics.Debug.WriteLine($"[AGENT-STATE] Compressed {oldMemories.Count} old memories");
        }
    }

    public class ConversationTurn
    {
        public DateTime Timestamp { get; set; }
        public string UserMessage { get; set; } = string.Empty;
        public string AgentResponse { get; set; } = string.Empty;
        public List<CadFunctionResult> FunctionResults { get; set; } = new();
    }

    public class ActionRecord
    {
        public DateTime Timestamp { get; set; }
        public string ActionName { get; set; } = string.Empty;
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public ObjectId? EntityId { get; set; }

        public override string ToString()
        {
            var status = Success ? "✅" : "❌";
            return $"{status} {ActionName}: {Message}";
        }
    }
}
