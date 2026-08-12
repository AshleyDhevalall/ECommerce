$env:CODEX_HOME="$PWD\.codex"; 
$env:OLLAMA_API_KEY="ADD_YOUR_OLLAMA_API_KEY_HERE"; 

$CodexBin = "$env:USERPROFILE\.codex\packages\standalone\releases\0.142.5-x86_64-pc-windows-msvc\bin"

# 2. Append it directly onto your active session PATH
$env:PATH = "$CodexBin;$env:PATH"

# 1. Initialize Codex in your repository (if not done already)
# codex init

# 2. Instruct Codex to evaluate the active plan inside PLANS.md and write the C# code
codex "/plan Review the active plan in PLANS.md step-by-step. Implement unit tests for each C# project, running dotnet test after each step. All tests must be added to the tests folder. Modify the plan to include task completion. Users should be able to see which tasks are completed and mark them as done by their list number."