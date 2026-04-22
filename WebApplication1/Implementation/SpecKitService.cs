using WebApplication1.Helper;
using WebApplication1.Interfaces;
using WebApplication1.Model;

namespace WebApplication1.Implementation
{
    public class SpecKitService
    {
        private static readonly Dictionary<string, SpecSession> _sessions = new();

        private readonly IAiService _ai;

        public SpecKitService(IAiService ai)
        {
            _ai = ai;
        }

        public SpecSession CreateSession(string constitution)
        {
            var session = new SpecSession
            {
                Constitution = constitution
            };

            _sessions[session.Id] = session;
            return session;
        }

        public SpecSession Get(string id)
        {
            return _sessions.ContainsKey(id) ? _sessions[id] : null;
        }
        public async Task<string> GenerateSpecification(string sessionId, string feature)
        {
            var session = Get(sessionId);

            var result = await _ai.SendRawPromptAsync($@"
Based on this constitution:

{session.Constitution}

Write a clear feature specification.

Feature:
{feature}
");

            session.Specification = result;
            return result;
        }
        public async Task<string> GeneratePlan(string sessionId)
        {
            var session = Get(sessionId);

            var result = await _ai.SendRawPromptAsync($@"
Based on:

CONSTITUTION:
{session.Constitution}

SPECIFICATION:
{session.Specification}

Generate technical architecture plan.
");

            session.Plan = result;
            return result;
        }
        public async Task<List<SpecTask>> GenerateTasks(string sessionId)
        {
            var session = Get(sessionId);

            var json = await _ai.SendRawPromptAsync($@"
Break this plan into tasks.

PLAN:
{session.Plan}

Return JSON:
[
  {{
    ""title"": """",
    ""description"": """"
  }}
]
");

            var tasks = JsonHelper.DeserializeListSafe<SpecTask>(json);

            for (int i = 0; i < tasks.Count; i++)
            {
                tasks[i].Order = i + 1;
            }

            session.Tasks = tasks;
            return tasks;
        }
        public async Task<List<string>> GenerateChecklist(string sessionId)
        {
            var session = Get(sessionId);

            var json = await _ai.SendRawPromptAsync($@"
Generate a QA checklist.

Based on tasks:

{string.Join("\n", session.Tasks.Select(t => t.Title))}

Return JSON array of strings.
");

            var checklist = JsonHelper.DeserializeListSafe<string>(json);

            session.Checklist = checklist;
            return checklist;
        }
    }
}
