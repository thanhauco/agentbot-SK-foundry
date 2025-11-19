using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

namespace AgentBot;

/// <summary>
/// Implements the 'Reflexion' or 'Self-Correction' pattern.
/// The service reviews an agent's response and corrects it if needed.
/// </summary>
public class SelfCorrectionService
{
    private readonly Kernel _kernel;

    public SelfCorrectionService(Kernel kernel)
    {
        _kernel = kernel;
    }

    public async Task<string> CorrectResponseAsync(string originalInput, string botResponse)
    {
        // 1. Define the 'Critic' persona
        var criticInstructions = """
            You are a rigorous Quality Assurance bot. 
            Review the BOT_RESPONSE to the USER_INPUT.
            Check for:
            - Information accuracy
            - Politeness and tone
            - Completeness
            
            If the response is good, return it exactly as is.
            If the response has errors or could be improved, provide a corrected, superior version of the response.
            Return ONLY the final response text.
            """;

        var chatHistory = new ChatHistory(criticInstructions);
        chatHistory.AddUserMessage($"USER_INPUT: {originalInput}\n\nBOT_RESPONSE: {botResponse}");

        var chatCompletion = _kernel.GetRequiredService<IChatCompletionService>();
        var correctedResponse = await chatCompletion.GetChatMessageContentAsync(chatHistory);

        return correctedResponse.Content ?? botResponse;
    }
}
