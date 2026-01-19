using Sample.GenAI.ChatbotUI.Models;

namespace Sample.GenAI.ChatbotUI.Services;

public class ChatService
{
    private readonly AIService _aiService;
    private readonly ILogger<ChatService> _logger;
    private ChatSession _currentSession = new();

    public ChatService(AIService aiService, ILogger<ChatService> logger)
    {
        _aiService = aiService;
        _logger = logger;
    }

    public ChatSession GetCurrentSession() => _currentSession;

    public void StartNewSession()
    {
        _currentSession = new ChatSession();
        _logger.LogInformation("Started new chat session: {SessionId}", _currentSession.Id);
    }

    public async Task<ChatMessage> SendMessageAsync(string userMessage)
    {
        // Add user message to session
        var userChatMessage = new ChatMessage
        {
            Content = userMessage,
            IsUser = true,
            Timestamp = DateTime.Now
        };
        _currentSession.Messages.Add(userChatMessage);

        _logger.LogInformation("User message: {Message}", userMessage);

        // Get AI response
        var aiResponseText = await _aiService.GetResponseAsync(userMessage, _currentSession);

        // Add AI response to session
        var aiChatMessage = new ChatMessage
        {
            Content = aiResponseText,
            IsUser = false,
            Timestamp = DateTime.Now
        };
        _currentSession.Messages.Add(aiChatMessage);

        _logger.LogInformation("AI response generated: {ResponseLength} characters", aiResponseText.Length);

        return aiChatMessage;
    }

    public List<ChatMessage> GetMessages() => _currentSession.Messages;

    public void ClearHistory()
    {
        _currentSession.Messages.Clear();
        _logger.LogInformation("Chat history cleared for session: {SessionId}", _currentSession.Id);
    }
}
