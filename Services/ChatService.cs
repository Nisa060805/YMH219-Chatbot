using System.Net.Http;
using System.Text;
using System.Text.Json;
using YMH219_Chatbot.Models;

namespace YMH219_Chatbot.Services
{
    public class ChatService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl = "http://localhost:11434/api/chat";
        private readonly List<ChatMessage> _history;
        private string _modelName;

        public IReadOnlyList<ChatMessage> History => _history.AsReadOnly();

        public ChatService(string modelName = "llama3.2", string systemPrompt = "Sen yardımcı bir üniversite ders asistanısın. Soruları kısa, net ve Türkçe yanıtla.")
        {
            _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(120) };
            _modelName = modelName;
            _history = new List<ChatMessage>();

            SetSystemPrompt(systemPrompt);
        }

        public void SetModel(string modelName)
        {
            _modelName = modelName;
        }

        public void SetSystemPrompt(string systemPrompt)
        {
            _history.RemoveAll(m => m.Role == "system");
            if (!string.IsNullOrWhiteSpace(systemPrompt))
            {
                _history.Insert(0, new ChatMessage { Role = "system", Content = systemPrompt });
            }
        }

        public void ClearHistory(string systemPrompt = "Sen yardımcı bir üniversite ders asistanısın. Soruları kısa, net ve Türkçe yanıtla.")
        {
            _history.Clear();
            SetSystemPrompt(systemPrompt);
        }

        public async Task<string> SendMessageAsync(string userMessage)
        {
            if (string.IsNullOrWhiteSpace(userMessage))
                throw new ArgumentException("Mesaj boş olamaz.");

            var userEntry = new ChatMessage { Role = "user", Content = userMessage };
            _history.Add(userEntry);

            var requestPayload = new OllamaChatRequest
            {
                Model = _modelName,
                Messages = _history,
                Stream = false
            };

            string jsonBody = JsonSerializer.Serialize(requestPayload);
            using var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            try
            {
                HttpResponseMessage response = await _httpClient.PostAsync(_apiUrl, content);
                response.EnsureSuccessStatusCode();

                string responseJson = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<OllamaChatResponse>(responseJson);

                string assistantReply = result?.Message?.Content ?? "Boş yanıt alındı.";
                _history.Add(new ChatMessage { Role = "assistant", Content = assistantReply });

                return assistantReply;
            }
            catch (HttpRequestException)
            {
                _history.Remove(userEntry);
                throw new InvalidOperationException("LLM servisine (Ollama) ulaşılamadı. Ollama'nın çalıştığından ve modelin yüklü olduğundan emin olun.");
            }
            catch (TaskCanceledException)
            {
                _history.Remove(userEntry);
                throw new TimeoutException("İstek zaman aşımına uğradı. Lütfen tekrar deneyin.");
            }
        }

        public async Task SaveHistoryToFileAsync(string filePath)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(_history, options);
            await File.WriteAllTextAsync(filePath, json, Encoding.UTF8);
        }

        public async Task LoadHistoryFromFileAsync(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("Kayıt dosyası bulunamadı.");

            string json = await File.ReadAllTextAsync(filePath, Encoding.UTF8);
            var loaded = JsonSerializer.Deserialize<List<ChatMessage>>(json);
            if (loaded != null)
            {
                _history.Clear();
                _history.AddRange(loaded);
            }
        }
    }
}
