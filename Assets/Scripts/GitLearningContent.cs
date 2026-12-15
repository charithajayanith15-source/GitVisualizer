using System;

/// <summary>Small, editable content catalogue shared by the learning guide and both tests.</summary>
public static class GitLearningContent
{
    public const int ModuleCount = 5;

    [Serializable]
    public class Step
    {
        public string title;
        public string explanation;
        public string command;
        public string modelHint;

        public Step(string title, string explanation, string command, string modelHint)
        {
            this.title = title;
            this.explanation = explanation;
            this.command = command;
            this.modelHint = modelHint;
        }
    }

    [Serializable]
    public class Question
    {
        public string prompt;
        public string[] choices;
        public int answer;
        public string explanation;

        public Question(string prompt, string a, string b, string c, string d, int answer, string explanation)
        {
            this.prompt = prompt;
            choices = new[] { a, b, c, d };
            this.answer = answer;
            this.explanation = explanation;
        }
    }

    public static readonly string[] ModuleNames =
    {
        "Working Directory", "Staging Area", "Git Commit", "Git Branching", "Git Merging"
    };

    public static Step[][] Steps =
    {
        new[] {
            new Step("Your project files", "The working directory is where you create and edit files. Git can see these changes, but they are not staged yet.", "git status", "File"),
            new Step("Review a change", "Check which files are new, modified, or deleted before choosing what belongs in your next snapshot.", "git diff", "Working"),
            new Step("Ready to stage", "You have explored the working directory. The next module shows how to select changes for a commit.", "git status --short", "File")
        },
        new[] {
            new Step("Choose a file", "The staging area is a preparation space. Select the changes you want included in the next commit.", "git status", "File"),
            new Step("Stage the change", "Add the selected file to the staging area. The original working copy remains available for more edits.", "git add filename.txt", "Staging"),
            new Step("Review what is staged", "Check the staged snapshot before saving it. You can stage one file or several specific files.", "git diff --staged", "Staging")
        },
        new[] {
            new Step("Create a snapshot", "A commit records the staged changes in the repository history.", "git status", "File"),
            new Step("Write a useful message", "Commit messages briefly describe why the change was made.", "git commit -m \"Add project notes\"", "Commit"),
            new Step("Inspect history", "Commits form a history. Each commit points to its parent and records a project snapshot.", "git log --oneline", "Commit")
        },
        new[] {
            new Step("Start from main", "A branch is a movable name pointing to a commit. The main branch can continue while you work separately.", "git branch", "Branch"),
            new Step("Create a feature branch", "Create a branch for a new feature so its commits stay separate while you work.", "git branch feature-login", "Branch"),
            new Step("Switch to the branch", "Switch your working copy to the new branch, then make and commit changes there.", "git switch feature-login", "Branch")
        },
        new[] {
            new Step("Choose the destination", "Switch to the branch that should receive the completed work, commonly main.", "git switch main", "Commit"),
            new Step("Combine the histories", "Merge brings the changes from another branch into the current branch.", "git merge feature-login", "Merge"),
            new Step("Resolve conflicts if needed", "If both branches changed the same lines, edit the file, stage the resolution, and complete the merge.", "git add filename.txt\ngit commit", "Conflict")
        }
    };

    // Each post-test question checks the same skill as its pre-test counterpart with different wording.
    public static Question[][] PreQuestions =
    {
        new[] {
            new Question("Where do you normally edit project files?", "Working directory", "Staging area", "Commit history", "Remote server", 0, "The working directory holds the files you are editing."),
            new Question("Which command summarizes changed and untracked files?", "git add", "git status", "git commit", "git merge", 1, "git status reports the state of your working tree and staging area."),
            new Question("What does git diff show by default?", "Unstaged line changes", "All remote branches", "The last commit message", "Ignored files", 0, "By default, git diff compares working tree changes with the index."),
            new Question("A changed file is visible in the working directory. Has it necessarily been committed?", "Yes, immediately", "Only if it is a .txt file", "No", "Only after pushing", 2, "Editing a file does not create a commit."),
            new Question("Which command gives a compact status view?", "git status --short", "git commit --short", "git diff --branch", "git init --short", 0, "The --short option prints a compact status format.")
        },
        new[] {
            new Question("What is the staging area for?", "Preparing changes for the next commit", "Publishing a website", "Deleting old branches", "Editing commit history", 0, "The index lets you choose which changes a commit contains."),
            new Question("How do you stage one file named notes.txt?", "git commit notes.txt", "git add notes.txt", "git merge notes.txt", "git switch notes.txt", 1, "git add stages the specified path."),
            new Question("Which command inspects staged changes?", "git diff --staged", "git status --remote", "git log --staged", "git branch --diff", 0, "git diff --staged compares the index with the latest commit."),
            new Question("Can you stage only selected files?", "No, Git stages every file", "Yes, by naming paths with git add", "Only on main", "Only after pushing", 1, "You can stage specific paths rather than every change."),
            new Question("After staging, where can you review the proposed snapshot?", "git diff --staged", "git switch", "git init", "git remote", 0, "Review the index before creating a commit.")
        },
        new[] {
            new Question("What does a commit represent?", "A saved repository snapshot", "A file editor", "A remote login", "A temporary folder", 0, "A commit records a project snapshot and metadata."),
            new Question("Which command creates a commit with a message?", "git status -m \"Fix\"", "git add -m \"Fix\"", "git commit -m \"Fix\"", "git log -m \"Fix\"", 2, "git commit -m supplies the commit message."),
            new Question("What should normally be committed?", "Staged changes", "Every file on the computer", "Only branches", "Untracked changes automatically", 0, "A commit records the contents currently staged in the index."),
            new Question("Which command lists recent commits?", "git log", "git add", "git status", "git switch", 0, "git log displays commit history."),
            new Question("Why write a clear commit message?", "To explain the change", "To rename the repository", "To stage all files", "To create a remote", 0, "Good messages make history easier to understand.")
        },
        new[] {
            new Question("What is a branch in Git?", "A movable reference to a line of work", "A copy of GitHub", "A deleted commit", "A text editor", 0, "A branch name points to a commit and advances as you commit."),
            new Question("Which command creates a branch named try-ui?", "git branch try-ui", "git add try-ui", "git merge try-ui", "git status try-ui", 0, "git branch creates a branch."),
            new Question("How do you switch to an existing branch?", "git switch try-ui", "git commit try-ui", "git diff try-ui", "git init try-ui", 0, "git switch changes the currently checked out branch."),
            new Question("Why work on a feature branch?", "To isolate work before integration", "To remove all commits", "To avoid saving files", "To replace the working directory", 0, "Branches let work progress independently before it is integrated."),
            new Question("What does git branch list by default?", "Local branches", "All file contents", "Commit diffs", "Installed editors", 0, "git branch lists local branches and marks the current branch.")
        },
        new[] {
            new Question("What does git merge do?", "Integrates another branch into the current branch", "Deletes the current commit", "Stages every file", "Creates a new repository", 0, "Merge combines the histories of branches."),
            new Question("Which branch receives a merge?", "The currently checked out branch", "Always the oldest branch", "Every remote branch", "No branch receives it", 0, "Run merge while on the destination branch."),
            new Question("What is a merge conflict?", "Git needs help reconciling overlapping edits", "A missing Git installation", "An untracked branch", "A successful push", 0, "Conflicts occur when Git cannot automatically combine changes."),
            new Question("After editing a conflicted file, what is a common next step?", "Stage the resolved file", "Delete the repository", "Run git init", "Switch to a random branch", 0, "Stage the resolved file to mark it resolved."),
            new Question("Which command merges feature into the current branch?", "git merge feature", "git branch feature", "git status feature", "git add feature", 0, "git merge takes the branch name to integrate.")
        }
    };

    public static Question[][] PostQuestions =
    {
        new[] {
            new Question("You are editing app.cs before staging it. Where is the edit?", "Working directory", "Index only", "Commit object", "Remote tracking branch", 0, "Edits first appear in the working directory."),
            new Question("How can you see whether files are modified or untracked?", "git status", "git merge", "git switch", "git commit", 0, "git status summarizes file states."),
            new Question("Which command compares unstaged edits with the index?", "git diff", "git log", "git branch", "git fetch", 0, "git diff shows changes not yet staged."),
            new Question("Does saving a file in an editor automatically make a Git commit?", "Yes", "No", "Only on Windows", "Only on main", 1, "Git commits are explicit snapshots created with git commit."),
            new Question("You want a compact list of changed paths and status codes. Use:", "git status --short", "git log --compact", "git add --short", "git switch --short", 0, "The short status format is designed for compact output.")
        },
        new[] {
            new Question("You want README.md included in your next snapshot. What do you run?", "git add README.md", "git merge README.md", "git log README.md", "git switch README.md", 0, "Stage the desired path with git add."),
            new Question("Which area records the exact content selected for the next commit?", "Index (staging area)", "Remote server", "Working tree only", "Tag list", 0, "The index holds the proposed next commit contents."),
            new Question("How do you view what is already staged?", "git diff --staged", "git diff --remote", "git branch --staged", "git init --staged", 0, "This compares staged content against HEAD."),
            new Question("Do you need to stage every changed file together?", "No, stage chosen paths", "Yes, always", "Only when merging", "Only on Linux", 0, "Git supports staging selected paths independently."),
            new Question("Before committing, you want to inspect the staged patch. Which command?", "git diff --staged", "git status --branch-only", "git switch", "git remote", 0, "Inspect the staged diff before committing.")
        },
        new[] {
            new Question("Which Git object saves a set of project changes in history?", "Commit", "Working directory", "Staging command", "Remote URL", 0, "A commit records a snapshot and points to its parent."),
            new Question("Choose the command to save staged work with message 'Fix typo'.", "git commit -m \"Fix typo\"", "git add -m \"Fix typo\"", "git status -m \"Fix typo\"", "git switch -m \"Fix typo\"", 0, "Use git commit -m followed by a message."),
            new Question("Which changes enter a normal commit?", "The staged snapshot", "All untracked files automatically", "Every remote branch", "Only file names", 0, "The commit is made from the current index."),
            new Question("To inspect the project timeline, use:", "git log", "git add", "git switch", "git clean", 0, "git log lists commits."),
            new Question("A useful commit message should describe:", "The purpose of the change", "Your computer model", "Every file in the repository", "The branch color", 0, "Messages help readers understand why a commit exists.")
        },
        new[] {
            new Question("A branch name usually points to:", "A commit in a line of development", "A particular text editor", "A folder outside the repository", "A staged file only", 0, "A branch is a reference that advances with new commits."),
            new Question("Create a branch called bugfix with which command?", "git branch bugfix", "git commit bugfix", "git add bugfix", "git merge bugfix", 0, "git branch creates the named branch."),
            new Question("To make bugfix the current branch, run:", "git switch bugfix", "git status bugfix", "git log bugfix", "git add bugfix", 0, "git switch checks out the named branch."),
            new Question("Branches are useful because they let you:", "Develop separately before combining work", "Remove the project history", "Skip all commits", "Edit the remote server offline", 0, "Independent work can be integrated when ready."),
            new Question("Which command shows local branch names?", "git branch", "git diff", "git add", "git commit", 0, "With no arguments, git branch lists local branches.")
        },
        new[] {
            new Question("You are on main and want its history to include topic. Run:", "git merge topic", "git branch topic", "git add topic", "git status topic", 0, "The current branch receives the merged topic history."),
            new Question("Before running git merge topic, which branch should you check out?", "The branch that should receive topic", "Always topic", "No branch", "A remote branch only", 0, "Merge applies to the current branch."),
            new Question("Git reports conflict markers in a file. What does that mean?", "Overlapping changes need a human decision", "The repository was deleted", "The branch is remote-only", "The merge already pushed", 0, "Git could not decide how to combine overlapping edits."),
            new Question("After you resolve a conflict in editor, what marks the resolution as ready?", "Stage the resolved file", "Run git init", "Delete both branches", "Run git status --ignored", 0, "Staging the resolved file tells Git it is resolved."),
            new Question("Which command integrates the branch named release?", "git merge release", "git switch --merge release", "git add release", "git diff release", 0, "git merge followed by the source branch integrates its work.")
        }
    };

    public static Question[] GetQuestions(int moduleIndex, bool postTest)
    {
        moduleIndex = Math.Max(0, Math.Min(ModuleCount - 1, moduleIndex));
        return postTest ? PostQuestions[moduleIndex] : PreQuestions[moduleIndex];
    }
}
