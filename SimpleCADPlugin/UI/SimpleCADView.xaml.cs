using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using SimpleCADPlugin.Core;
using System.Threading;
using System.Linq;
using System.Threading.Tasks;

namespace SimpleCADPlugin.UI
{
    public partial class SimpleCADView : UserControl
    {
        // Usar nuevo servicio ReAct que implementa el patrón del informe de arquitectura
        private ReActAgenticService? _reactService;
        private DiagnosticAgenticService? _diagnosticService; // Mantener como fallback
        private CancellationTokenSource? _cancellationTokenSource;
        private bool _isProcessing = false;
        private bool _useReActMode = true; // Alternar entre modos

        public SimpleCADView()
        {
            InitializeComponent();
            InitializeAIService();
        }

        private void InitializeAIService()
        {
            try
            {
                // API Key configurada directamente
                var apiKey = "AIzaSyA1YSH9kCVldNT1H4y17_-pYXqgH1kqMB0";

                // Inicializar ambos servicios
                _reactService = new ReActAgenticService(apiKey, "gemini-2.5-flash");
                _diagnosticService = new DiagnosticAgenticService(apiKey, "gemini-2.5-flash");
                
                var serviceMode = _useReActMode ? "ReAct (Arquitectura Avanzada)" : "Diagnóstico (Fallback)";
                AddMessageToChat("Sistema", $"🚀 Servicios inicializados - Modo: {serviceMode}", true);
                
                // Mostrar ruta del archivo de log
                var logPath = FileLogger.GetLogFilePath();
                if (!string.IsNullOrEmpty(logPath))
                {
                    AddMessageToChat("Sistema", $"📝 Logs guardándose en: {logPath}", true);
                }
                
                AddMessageToChat("Sistema", "💡 Comando especial: 'cambiar modo' para alternar entre servicios", true);
            }
            catch (Exception ex)
            {
                AddMessageToChat("Sistema", $"❌ Error al inicializar servicios: {ex.Message}", true);
            }
        }

        private async void SendButton_Click(object sender, RoutedEventArgs e)
        {
            await ProcessUserInput();
        }

        private async void InputTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && !Keyboard.Modifiers.HasFlag(ModifierKeys.Shift))
            {
                e.Handled = true;
                await ProcessUserInput();
            }
        }

        private async Task ProcessUserInput()
        {
            if (_isProcessing) return;

            var userMessage = InputTextBox.Text.Trim();
            if (string.IsNullOrEmpty(userMessage)) return;

            // Comando especial para cambiar modo
            if (userMessage.ToLower().Contains("cambiar modo"))
            {
                _useReActMode = !_useReActMode;
                var newMode = _useReActMode ? "ReAct (Arquitectura Avanzada)" : "Diagnóstico (Fallback)";
                AddMessageToChat("Sistema", $"🔄 Modo cambiado a: {newMode}", true);
                InputTextBox.Text = "";
                return;
            }

            _isProcessing = true;
            _cancellationTokenSource = new CancellationTokenSource();

            try
            {
                // Limpiar input y mostrar mensaje del usuario
                InputTextBox.Text = "";
                AddMessageToChat("Usuario", userMessage, false);
                UpdateStatus("Procesando...");
                UpdateUI();

                string response;
                
                if (_useReActMode && _reactService != null)
                {
                    // Usar servicio ReAct avanzado
                    UpdateStatus("Ejecutando patrón ReAct (Análisis → Planificación → Ejecución → Evaluación)...");
                    var agentResponse = await _reactService.ProcessCommandAsync(userMessage, _cancellationTokenSource.Token);
                    
                    response = FormatReActResponse(agentResponse);
                    
                    // Mostrar detalles adicionales si hay múltiples pasos
                    if (agentResponse.TotalSteps > 1)
                    {
                        AddMessageToChat("Sistema", 
                            $"📊 Análisis ReAct: {agentResponse.TotalSteps} pasos ejecutados, " +
                            $"{agentResponse.SuccessfulSteps} exitosos", true);
                    }
                }
                else if (_diagnosticService != null)
                {
                    // Usar servicio diagnóstico como fallback
                    UpdateStatus("Ejecutando función(es) diagnósticas...");
                    
                    if (DetectComplexTask(userMessage))
                    {
                        response = await _diagnosticService.ProcessComplexTaskAsync(userMessage, _cancellationTokenSource.Token);
                    }
                    else
                    {
                        response = await _diagnosticService.ProcessMessageAsync(userMessage, _cancellationTokenSource.Token);
                    }
                }
                else
                {
                    response = "❌ No hay servicios disponibles";
                }
                
                AddMessageToChat("AI", response, true);
                UpdateStatus("Listo");
            }
            catch (OperationCanceledException)
            {
                AddMessageToChat("Sistema", "⏹️ Operación cancelada", true);
                UpdateStatus("Cancelado");
            }
            catch (Exception ex)
            {
                AddMessageToChat("Sistema", $"❌ Error: {ex.Message}", true);
                UpdateStatus("Error");
            }
            finally
            {
                _isProcessing = false;
                UpdateUI();
                _cancellationTokenSource?.Dispose();
                _cancellationTokenSource = null;
            }
        }

        private string FormatReActResponse(AgentResponse agentResponse)
        {
            if (agentResponse.Success)
            {
                return agentResponse.Message;
            }
            else
            {
                var failedResults = agentResponse.ExecutionResults.Where(r => !r.Success).ToList();
                if (failedResults.Any())
                {
                    var errorDetails = string.Join(", ", failedResults.Select(r => r.Message));
                    return $"{agentResponse.Message}\n\n🔍 Detalles de errores: {errorDetails}";
                }
                return agentResponse.Message;
            }
        }

        private bool DetectComplexTask(string message)
        {
            var complexKeywords = new[]
            {
                "dibuja", "dibujar", "crear", "hace", "haz", "construye", 
                "mariposa", "casa", "robot", "figura", "múltiples", "varios",
                "completo", "completa", "diseño", "plano"
            };

            var lowerMessage = message.ToLower();
            return complexKeywords.Any(keyword => lowerMessage.Contains(keyword));
        }

        private void AddMessageToChat(string sender, string message, bool isSystem)
        {
            var messageBorder = CreateMessageBorder(sender, message, isSystem);
            ChatPanel.Children.Add(messageBorder);
            ScrollToBottom();
        }

        private Border CreateMessageBorder(string sender, string message, bool isSystem)
        {
            var border = new Border
            {
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(12),
                Margin = new Thickness(0, 0, isSystem ? 0 : 40, 10)
            };

            if (sender == "Usuario")
            {
                border.Background = new SolidColorBrush(Color.FromRgb(0x34, 0x98, 0xDB));
                border.HorizontalAlignment = HorizontalAlignment.Right;
                border.Margin = new Thickness(40, 0, 0, 10);
            }
            else if (sender == "AI")
            {
                border.Background = new SolidColorBrush(Color.FromRgb(0x2E, 0xCC, 0x71));
                border.HorizontalAlignment = HorizontalAlignment.Left;
            }
            else // Sistema
            {
                border.Background = new SolidColorBrush(Color.FromRgb(0xF3, 0x9C, 0x12));
                border.HorizontalAlignment = HorizontalAlignment.Center;
            }

            var stackPanel = new StackPanel();
            
            // Header con el nombre del sender
            var headerText = new TextBlock
            {
                Text = sender,
                FontWeight = FontWeights.Bold,
                FontSize = 10,
                Foreground = Brushes.White,
                Opacity = 0.8,
                Margin = new Thickness(0, 0, 0, 4)
            };
            
            // Mensaje
            var messageText = new TextBlock
            {
                Text = message,
                TextWrapping = TextWrapping.Wrap,
                FontSize = 12,
                Foreground = Brushes.White,
                LineHeight = 16
            };

            stackPanel.Children.Add(headerText);
            stackPanel.Children.Add(messageText);
            border.Child = stackPanel;

            return border;
        }

        private void ScrollToBottom()
        {
            ChatScrollViewer.ScrollToBottom();
        }

        private void UpdateStatus(string status)
        {
            StatusText.Text = status;
        }

        private void UpdateUI()
        {
            var hasService = (_useReActMode && _reactService != null) || (!_useReActMode && _diagnosticService != null);
            SendButton.IsEnabled = !_isProcessing && hasService;
            InputTextBox.IsEnabled = !_isProcessing;
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            if (_isProcessing) return;

            // Limpiar chat UI
            ChatPanel.Children.Clear();
            
            // Añadir mensaje de bienvenida nuevamente
            var serviceMode = _useReActMode ? "ReAct (Arquitectura Avanzada)" : "Diagnóstico (Fallback)";
            AddMessageToChat("Sistema", $"🧹 Chat limpiado - Modo: {serviceMode}", true);
            AddMessageToChat("Sistema", "💡 Comando especial: 'cambiar modo' para alternar entre servicios", true);
            
            // Limpiar historial de ambos servicios
            _reactService?.ClearHistory();
            _diagnosticService?.ClearHistory();
            
            UpdateStatus("Chat limpiado - Listo");
        }

        // Cleanup al destruir el control
        public void Cleanup()
        {
            _cancellationTokenSource?.Cancel();
            _reactService?.Dispose();
            _diagnosticService?.Dispose();
        }
    }
}
