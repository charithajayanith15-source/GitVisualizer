using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

/// <summary>Single-scene Git AR lesson app. UI is created at runtime so all controls have working actions.</summary>
public sealed class GitARLearningApp : MonoBehaviour
{
    [Serializable] private class Step { public string title, body, command, cue; }
    [Serializable] private class Lesson { public string title, objective, model; public Step[] steps; }
    private static readonly Lesson[] DefaultLessons = {
        new Lesson { title="1  Working tree & staging", objective="Explain the working tree and stage selected changes.", model="Staging", steps=new[] {
            S("Edit a file", "Your working tree holds the files you are changing. Git compares them with the last commit.", "working tree → file edit", "Tap the blue file to inspect it."),
            S("Inspect changes", "Review the diff before choosing what belongs in the next snapshot.", "git status\ngit diff", "The file changes; the repository stays safe."),
            S("Stage selected work", "The staging area is a deliberate preview of the next commit.", "git add README.md", "Move the file into the green staging area."),
            S("Check the staged diff", "Staging lets you commit a focused set of changes.", "git diff --staged", "Review before you commit.") } },
        new Lesson { title="2  Commits & history", objective="Create a commit and read the project history.", model="Commits", steps=new[] {
            S("Commit staged work", "A commit records staged content with a message and a parent reference.", "git commit -m \"Explain Git\"", "Tap the commit node to reveal its snapshot."),
            S("Read the history", "Each commit points back to its parent, forming a history graph.", "git log --oneline --graph", "Follow the chain from newest to oldest."),
            S("Inspect a snapshot", "A commit identifies exact content; it is not just a label.", "git show HEAD", "Compare the snapshot with your working tree."),
            S("Use clear messages", "Describe the change so collaborators can scan history.", "git commit -m \"Add Git lesson\"", "A useful message explains the change.") } },
        new Lesson { title="3  Branches", objective="Create and switch branches without losing work.", model="Branches", steps=new[] {
            S("Create a branch", "A branch is a lightweight name pointing to a commit.", "git branch feature/glossary", "The new rail starts at the current commit."),
            S("Switch context", "HEAD identifies the branch or commit you currently have checked out.", "git switch feature/glossary", "Tap a branch rail to follow it."),
            S("Develop separately", "Independent branches let features progress without changing main.", "git commit -am \"Add glossary\"", "New commits extend only this branch."),
            S("Return to main", "Switching branches updates the working tree to that branch's snapshot.", "git switch main", "Choose the branch you want to continue.") } },
        new Lesson { title="4  Merge & conflicts", objective="Merge a branch and resolve a conflict deliberately.", model="Merge", steps=new[] {
            S("Start a merge", "A merge combines histories. Git can complete it automatically when changes fit.", "git switch main\ngit merge feature/glossary", "The two branch rails meet at a merge point."),
            S("Recognize a conflict", "Conflicts need a person to choose the intended combined content.", "<<<<<<< HEAD\n=======\n>>>>>>> feature/glossary", "Tap the conflict marker to inspect both versions."),
            S("Resolve and stage", "Edit the file, remove markers, then stage the resolved result.", "git add README.md", "The marker clears after resolution."),
            S("Finish the merge", "A merge commit records both parent histories when needed.", "git commit", "Check that the combined branch is coherent.") } },
        new Lesson { title="5  Remotes & pull requests", objective="Synchronize a remote branch and review a proposed change.", model="Remote", steps=new[] {
            S("Connect a remote", "A remote is a named reference to another repository location.", "git remote add origin <url>", "Tap the remote repository to inspect it."),
            S("Fetch updates", "Fetch downloads remote history without changing your current branch.", "git fetch origin", "Remote-tracking branches show fetched work."),
            S("Publish a branch", "Push shares your local commits with the remote repository.", "git push -u origin feature/glossary", "Your branch is now available for review."),
            S("Open a pull request", "A pull request proposes review and integration into a target branch.", "Compare feature/glossary → main", "Review, discuss, then merge the proposal.") } }
    };
    private static readonly string[,] DefaultQuestions = {
        {"Where do selected changes wait before a commit?","Working tree","Staging area","Remote","Branch","1"},
        {"Which command reviews unstaged edits?","git log","git diff","git push","git branch","1"},
        {"Which command stages one file?","git add README.md","git fetch","git merge","git remote","0"},
        {"What does staging let you choose?","The changes in the next commit","A remote URL","A branch color","The repository owner","0"},
        {"Which command reviews staged changes?","git diff --staged","git switch","git clone","git status -b","0"},
        {"What does a commit record?","A snapshot of staged content","A running server","A pull request comment","A directory listing","0"},
        {"What does git log show?","Commit history","Only unstaged files","Remote passwords","Merge conflicts only","0"},
        {"What does HEAD usually identify?","Current checked-out position","The oldest file","The remote URL","A conflict marker","0"},
        {"Why write a clear commit message?","To explain the recorded change","To stage every file","To rename the branch","To download history","0"},
        {"Which command shows a commit snapshot?","git show HEAD","git add HEAD","git fetch HEAD","git branch HEAD","0"},
        {"A branch name points to what?","A commit","A folder","A user account","A diff view","0"},
        {"Which command creates a branch?","git branch feature","git diff feature","git status feature","git show feature","0"},
        {"Which command switches to a branch?","git switch feature","git add feature","git fetch feature","git diff feature","0"},
        {"Why use a feature branch?","Develop separately from main","Delete the history","Replace the staging area","Skip review","0"},
        {"After a new commit on a branch, what moves?","That branch reference","All remote branches","Every file in GitHub","The commit's parent","0"},
        {"What does a merge combine?","Histories from branches","User accounts","Repositories on disk","Staged and unstaged labels","0"},
        {"When may Git report a conflict?","Both branches changed overlapping content","A commit has a message","A branch has a name","A file is staged","0"},
        {"Who chooses the intended conflict resolution?","A developer reviews the alternatives","Git always picks correctly","The branch label","The remote URL","0"},
        {"What should you do after editing a conflict?","Remove markers and stage the resolved file","Delete the repository","Run git fetch only","Rename HEAD","0"},
        {"A merge commit can have how many parents?","Two","Zero only","Exactly one","Twenty-five","0"},
        {"What is a Git remote?","A named reference to another repository","A local staging area","A commit message","A conflict marker","0"},
        {"What does git fetch do?","Downloads remote history","Publishes local changes","Creates a commit","Resolves every conflict","0"},
        {"What does git push do?","Publishes commits to a remote","Stages a local file","Opens a local branch","Displays a diff","0"},
        {"What does a pull request propose?","Review and integration of changes","Deleting commit history","Changing local file permissions","Staging a file","0"},
        {"What does git pull generally combine?","Fetching and integrating remote changes","Staging and committing","Branching and deleting","Reviewing and approving","0"}
    };
    private Lesson[] lessons = DefaultLessons;
    private string[,] questions = DefaultQuestions;
    private readonly List<GameObject> spawned = new List<GameObject>();
    private readonly List<Material> modelMaterials = new List<Material>();
    private Canvas canvas; private TextMeshProUGUI titleText, bodyText, codeText, statusText, stepText;
    private Button challengeButton;
    private GameObject homePanel, lessonPanel, quizPanel; private int module, step, quizIndex, quizScore; private bool postQuiz;
    private bool challengeDone;
    private ARRaycastManager raycaster; private ARPlaneManager planes; private GameObject activeModel; private bool modelPlaced;
    private Quaternion stepModelRotation=Quaternion.identity;
    private float statusMessageUntil;
    private Material planeEdgeMaterial;
    private Transform[] animatedParts=Array.Empty<Transform>();
    private Vector3[] animationBasePositions=Array.Empty<Vector3>(), animationBaseScales=Array.Empty<Vector3>();
    private Quaternion[] animationBaseRotations=Array.Empty<Quaternion>();
    private int animationMode;
    private float animationClock;
    private Quaternion placementRotation=Quaternion.identity, gestureRotation=Quaternion.identity;
    private readonly HashSet<int> uiTouchIds=new HashSet<int>();
    private PointerEventData uiPointerData;
    private EventSystem uiEventSystem;
    private readonly List<RaycastResult> uiRaycastResults=new List<RaycastResult>();
    private static readonly List<ARRaycastHit> Hits = new List<ARRaycastHit>();
    private readonly Color ink = new Color(.055f,.09f,.16f), cyan = new Color(.1f,.78f,.91f), mint = new Color(.31f,.88f,.65f);
    private void Awake() { LoadContentAsset(); SetupAR(); BuildUI(); ShowHome(); }
    private void LoadContentAsset()
    {
        var data = Resources.Load<GitARLessonContent>("GitARLessonContent");
        if (!data || data.modules == null || data.modules.Length != lessons.Length || data.questions == null || data.questions.Length < 20) return;
        for (int m=0;m<lessons.Length;m++) { var d=data.modules[m]; if(d.steps==null||d.steps.Length==0)continue; var steps=new Step[d.steps.Length]; for(int i=0;i<steps.Length;i++)steps[i]=S(d.steps[i].title,d.steps[i].explanation,d.steps[i].command,d.steps[i].interactionCue); lessons[m]=new Lesson{title=d.title,objective=d.objective,model=d.modelKey,steps=steps}; }
        questions=new string[data.questions.Length,6];
        for(int i=0;i<data.questions.Length;i++){var q=data.questions[i];if(q.answers==null||q.answers.Length!=4)continue;questions[i,0]=q.prompt;for(int a=0;a<4;a++)questions[i,a+1]=q.answers[a];questions[i,5]=q.correctAnswer.ToString();}
    }
    public static void CreateDefaultContentAsset()
    {
#if UNITY_EDITOR
        const string folder="Assets/Resources"; if(!UnityEditor.AssetDatabase.IsValidFolder(folder))UnityEditor.AssetDatabase.CreateFolder("Assets","Resources");
        var data=UnityEditor.AssetDatabase.LoadAssetAtPath<GitARLessonContent>(folder+"/GitARLessonContent.asset"); if(!data){data=ScriptableObject.CreateInstance<GitARLessonContent>();UnityEditor.AssetDatabase.CreateAsset(data,folder+"/GitARLessonContent.asset");}
        data.modules=new GitARLessonContent.ModuleData[DefaultLessons.Length];
        for(int m=0;m<DefaultLessons.Length;m++){var l=DefaultLessons[m];var steps=new GitARLessonContent.StepData[l.steps.Length];for(int i=0;i<steps.Length;i++){var s=l.steps[i];steps[i]=new GitARLessonContent.StepData{title=s.title,explanation=s.body,command=s.command,interactionCue=s.cue};}data.modules[m]=new GitARLessonContent.ModuleData{title=l.title,objective=l.objective,modelKey=l.model,steps=steps};}
        data.questions=new GitARLessonContent.QuestionData[DefaultQuestions.GetLength(0)];for(int i=0;i<data.questions.Length;i++){data.questions[i]=new GitARLessonContent.QuestionData{prompt=DefaultQuestions[i,0],answers=new[]{DefaultQuestions[i,1],DefaultQuestions[i,2],DefaultQuestions[i,3],DefaultQuestions[i,4]},correctAnswer=int.Parse(DefaultQuestions[i,5])};}
        UnityEditor.EditorUtility.SetDirty(data);UnityEditor.AssetDatabase.SaveAssets();
#endif
    }
    private void Update() { HandleTouch(); AnimateModel(); if(activeModel){stepModelRotation=(modelPlaced?placementRotation:Quaternion.identity)*Quaternion.Euler(0,step*24f,0)*gestureRotation;activeModel.transform.rotation=Quaternion.Slerp(activeModel.transform.rotation,stepModelRotation,Time.deltaTime*2.5f);} if(statusText==null||Time.time<=statusMessageUntil)return;if(ARSession.state==ARSessionState.SessionTracking){int planeCount=planes?planes.trackables.count:0;statusText.text=modelPlaced?"Placed  •  drag on a highlighted plane to move":planeCount>0?"Surface found  •  tap a highlighted plane to place the model":"Tracking  •  move slowly over a flat surface";}else if(ARSession.state==ARSessionState.Unsupported)statusText.text="AR unavailable  •  continue with the preview model";else if(ARSession.state==ARSessionState.NeedsInstall||ARSession.state==ARSessionState.Installing)statusText.text="Install Google Play Services for AR, then reopen the app"; }
    private void SetupAR()
    {
        raycaster=FindAnyObjectByType<ARRaycastManager>();planes=FindAnyObjectByType<ARPlaneManager>();
        if(!planes)return;
        CreatePlaneMaterials();planes.trackablesChanged.AddListener(OnPlanesChanged);
        foreach(var plane in planes.trackables)AddPlaneVisualization(plane);
    }
    private void OnDestroy()
    {
        if(planes)planes.trackablesChanged.RemoveListener(OnPlanesChanged);
        if(planeEdgeMaterial)Destroy(planeEdgeMaterial);
    }
    private void CreatePlaneMaterials()
    {
        var shader=Shader.Find("Universal Render Pipeline/Unlit")??Shader.Find("Unlit/Color");
        planeEdgeMaterial=new Material(shader){name="GitAR detected plane outline",color=new Color(.12f,.82f,1f,1f)};
        planeEdgeMaterial.SetColor("_BaseColor",new Color(.12f,.82f,1f,1f));
    }
    private void OnPlanesChanged(ARTrackablesChangedEventArgs<ARPlane> changes)
    {
        foreach(var plane in changes.added)AddPlaneVisualization(plane);
    }
    private void AddPlaneVisualization(ARPlane plane)
    {
        if(!plane||plane.GetComponent<ARPlaneMeshVisualizer>())return;
        var outline=plane.GetComponent<LineRenderer>()??plane.gameObject.AddComponent<LineRenderer>();outline.useWorldSpace=false;outline.loop=true;outline.widthMultiplier=.02f;outline.sharedMaterial=planeEdgeMaterial;outline.startColor=new Color(.12f,.82f,1f,1f);outline.endColor=outline.startColor;outline.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;outline.receiveShadows=false;
        plane.gameObject.AddComponent<ARPlaneMeshVisualizer>();
    }
    private void BuildUI()
    {
        if (FindAnyObjectByType<EventSystem>() == null) { var e = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule)); }
        var root = new GameObject("GitAR Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)); canvas = root.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = root.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1080,1920); scaler.matchWidthOrHeight = .5f;
        var bg = Panel(root.transform,"Background",new Color(.035f,.055f,.10f, .88f),new Vector2(0,.88f),new Vector2(1,1));
        Label(bg.transform,"GIT  /  FIELD GUIDE",22,cyan, new Vector2(.06f,.55f),new Vector2(.8f,.9f),TextAlignmentOptions.Left);
        statusText=Label(bg.transform,"Scan a surface to place the Git model",19,Color.white,new Vector2(.06f,.1f),new Vector2(.94f,.48f),TextAlignmentOptions.Left);
        Color panelColor=new Color(ink.r,ink.g,ink.b,.94f);
        homePanel=Panel(root.transform,"Home",panelColor,new Vector2(0,0),new Vector2(1,.50f));
        lessonPanel=Panel(root.transform,"Lesson",panelColor,new Vector2(0,0),new Vector2(1,.50f)); lessonPanel.SetActive(false);
        quizPanel=Panel(root.transform,"Quiz",panelColor,new Vector2(0,0),new Vector2(1,.50f)); quizPanel.SetActive(false);
        titleText=Label(lessonPanel.transform,"Lesson title",32,Color.white,new Vector2(.06f,.76f),new Vector2(.94f,.95f),TextAlignmentOptions.Left);
        stepText=Label(lessonPanel.transform,"Step 1 / 4",20,cyan,new Vector2(.06f,.68f),new Vector2(.94f,.75f),TextAlignmentOptions.Left);
        bodyText=Label(lessonPanel.transform,"Lesson explanation",24,Color.white,new Vector2(.06f,.39f),new Vector2(.94f,.67f),TextAlignmentOptions.TopLeft);
        codeText=Label(lessonPanel.transform,"Command",22,mint,new Vector2(.06f,.25f),new Vector2(.94f,.38f),TextAlignmentOptions.TopLeft);
        challengeButton=Button(lessonPanel.transform,"CHALLENGE",new Vector2(.06f,.155f),new Vector2(.94f,.235f),CheckChallenge);
        Button(lessonPanel.transform,"‹ BACK",new Vector2(.04f,.04f),new Vector2(.29f,.14f),()=>{step=Mathf.Max(0,step-1);RefreshStep();});
        Button(lessonPanel.transform,"NEXT ›",new Vector2(.36f,.04f),new Vector2(.61f,.14f),NextStep);
        Button(lessonPanel.transform,"MODULES",new Vector2(.68f,.04f),new Vector2(.96f,.14f),ShowHome);
        BuildHome();
    }
    private void BuildHome()
    {
        Label(homePanel.transform,"GIT, IN YOUR HANDS",33,Color.white,new Vector2(.06f,.84f),new Vector2(.94f,.96f),TextAlignmentOptions.Left);
        Label(homePanel.transform,"Explore version control with five short AR lessons. Scan a flat surface; use the 3D model or explore in preview mode.",19,new Color(.78f,.83f,.9f),new Vector2(.06f,.72f),new Vector2(.94f,.84f),TextAlignmentOptions.TopLeft);
        Button(homePanel.transform,"PRE-QUIZ",new Vector2(.06f,.62f),new Vector2(.94f,.70f),()=>StartQuiz(false));
        for(int i=0;i<lessons.Length;i++){int n=i; float top=.59f-i*.105f; Button(homePanel.transform,lessons[i].title,new Vector2(.06f,top-.085f),new Vector2(.94f,top),()=>OpenLesson(n));}
        Button(homePanel.transform,"POST-QUIZ",new Vector2(.06f,.035f),new Vector2(.94f,.105f),()=>StartQuiz(true));
    }
    private void ShowHome(){homePanel.SetActive(true); lessonPanel.SetActive(false); quizPanel.SetActive(false); ClearModel();}
    private void OpenLesson(int index){module=index;step=0;challengeDone=false;homePanel.SetActive(false);lessonPanel.SetActive(true);quizPanel.SetActive(false);BuildModel(index);RefreshStep();}
    private void RefreshStep(){var l=lessons[module];var s=l.steps[step];titleText.text=l.title;stepText.text=$"STEP {step+1} / {l.steps.Length}   •   {l.objective}";bodyText.text=s.title+"\n\n"+s.body;string[] codeLines=s.command.Split('\n');codeText.text="<color=#66E3B5>› "+codeLines[0]+"</color>";for(int i=1;i<codeLines.Length;i++)codeText.text+="\n  "+codeLines[i];codeText.text+="\n\n↳ "+s.cue;challengeButton.gameObject.SetActive(step==l.steps.Length-1);if(step==l.steps.Length-1){string[] targets={"SELECT A CHANGE","TAP A COMMIT","TAP A BRANCH RAIL","TAP THE CONFLICT MARKER","TAP THE PULL REQUEST"};challengeButton.GetComponentInChildren<TextMeshProUGUI>().text="TRY: "+targets[module];}if(activeModel)stepModelRotation=Quaternion.Euler(0,step*24f,0);}
    private void NextStep(){if(step<lessons[module].steps.Length-1){step++;RefreshStep();}else{ShowHome();}}
    private void CheckChallenge(){statusText.text=challengeDone?"Challenge complete  •  "+lessons[module].objective:"Try the model action shown on this button, then check again.";statusMessageUntil=Time.time+3f;}
    private void StartQuiz(bool post){ClearModel();postQuiz=post;quizScore=0;quizIndex=0;homePanel.SetActive(false);lessonPanel.SetActive(false);quizPanel.SetActive(true);ShowQuestion();}
    private void ShowQuestion(){foreach(Transform c in quizPanel.transform) Destroy(c.gameObject);int qi=quizIndex; Label(quizPanel.transform,postQuiz?"POST-QUIZ":"PRE-QUIZ",30,cyan,new Vector2(.06f,.86f),new Vector2(.94f,.96f),TextAlignmentOptions.Left); Label(quizPanel.transform,$"QUESTION {quizIndex+1} / 25",19,Color.white,new Vector2(.06f,.78f),new Vector2(.94f,.85f),TextAlignmentOptions.Left); Label(quizPanel.transform,questions[qi,0],25,Color.white,new Vector2(.06f,.57f),new Vector2(.94f,.77f),TextAlignmentOptions.TopLeft); string[] opts={questions[qi,1],questions[qi,2],questions[qi,3],questions[qi,4]}; for(int i=0;i<4;i++){int choice=i;float top=.54f-i*.115f;Button(quizPanel.transform,opts[i],new Vector2(.06f,top-.09f),new Vector2(.94f,top),()=>Answer(choice==int.Parse(questions[qi,5])));} }
    private void Answer(bool correct){if(correct)quizScore++;quizIndex++;if(quizIndex<questions.GetLength(0)){ShowQuestion();return;}PlayerPrefs.SetInt(postQuiz?"GitAR.PostScore":"GitAR.PreScore",quizScore);PlayerPrefs.Save();foreach(Transform c in quizPanel.transform)Destroy(c.gameObject);Label(quizPanel.transform,$"{(postQuiz?"Post":"Pre")}-quiz complete\nScore: {quizScore} / {questions.GetLength(0)}",30,Color.white,new Vector2(.06f,.5f),new Vector2(.94f,.78f),TextAlignmentOptions.Center);Button(quizPanel.transform,"BACK TO MODULES",new Vector2(.08f,.12f),new Vector2(.92f,.22f),ShowHome);}
    private void BuildModel(int index){ClearModel();placementRotation=Quaternion.identity;gestureRotation=Quaternion.identity;string[] names={"Staging","Commits","Branches","Merge","Remote"}; activeModel=new GameObject("Git Concept • "+names[index]); activeModel.transform.position=Camera.main?Camera.main.transform.position+Camera.main.transform.forward*1.25f+Camera.main.transform.up*.35f:new Vector3(0,.35f,1.25f); activeModel.transform.rotation=Quaternion.identity; activeModel.transform.localScale=Vector3.one*.16f; var material=new Material(Shader.Find("Universal Render Pipeline/Lit")??Shader.Find("Standard")){color=cyan}; var green=new Material(material){color=mint};var orange=new Material(material){color=new Color(1,.58f,.21f)};var red=new Material(material){color=Color.red};modelMaterials.Add(material);modelMaterials.Add(green);modelMaterials.Add(orange);modelMaterials.Add(red);MakeLabel(activeModel.transform,names[index],new Vector3(0,.55f,0),material);
        if(index==0){var file=Cube(activeModel.transform,"README.md",new Vector3(-.65f,0,0),new Vector3(.55f,.45f,.35f),material);MakeLabel(file.transform,"FILE",Vector3.up*.7f,material);Cube(activeModel.transform,"Staging area",new Vector3(.65f,0,0),new Vector3(.8f,.08f,.8f),green);for(int i=0;i<3;i++)Cube(activeModel.transform,"Change",new Vector3(.35f+i*.28f,.16f,0),Vector3.one*.14f,orange);}
        else if(index==1){for(int i=0;i<5;i++){var c=Sphere(activeModel.transform,"Commit "+i,new Vector3((i-2)*.48f,0,0),.25f, i==4?green:material);if(i>0)Connector(activeModel.transform,new Vector3((i-2)*.48f-.2f,0,0),new Vector3((i-3)*.48f+.2f,0,0),orange);MakeLabel(c.transform,"C"+(i+1),Vector3.up*.7f,material);}}
        else if(index==2){for(int i=0;i<6;i++){float y=i<3?i*.28f:(5-i)*.28f;Cube(activeModel.transform,"Branch rail",new Vector3((i-2.5f)*.32f,y,0),Vector3.one*.18f,i<3?material:green);if(i>0)Connector(activeModel.transform,new Vector3((i-2.5f)*.32f-.12f,y,0),new Vector3((i-3.5f)*.32f+.12f,(i-1<3?(i-1)*.28f:(5-(i-1))*.28f),0),orange);}}
        else if(index==3){for(int i=0;i<3;i++)Sphere(activeModel.transform,"Commit",new Vector3((i-1)*.5f,.28f,0),.23f,material);Sphere(activeModel.transform,"Merge commit",new Vector3(0,-.38f,0),.3f,green);Connector(activeModel.transform,new Vector3(-.5f,.2f,0),new Vector3(-.12f,-.28f,0),orange);Connector(activeModel.transform,new Vector3(.5f,.2f,0),new Vector3(.12f,-.28f,0),orange);Cube(activeModel.transform,"Conflict marker",new Vector3(0,.9f,0),new Vector3(1.15f,.08f,.12f),red);}
        else {Cube(activeModel.transform,"Local repo",new Vector3(-.7f,0,0),Vector3.one*.6f,material);Cube(activeModel.transform,"Remote repo",new Vector3(.7f,0,0),Vector3.one*.6f,green);Connector(activeModel.transform,new Vector3(-.3f,.1f,0),new Vector3(.3f,.1f,0),orange);Cube(activeModel.transform,"Pull request",new Vector3(0,.55f,0),new Vector3(.85f,.25f,.16f),orange);}
        ConfigureModelAnimation(index);modelPlaced=false; }
    private void ConfigureModelAnimation(int mode)
    {
        animationMode=mode;animationClock=0;var selected=new List<Transform>();
        foreach(var part in activeModel.GetComponentsInChildren<Transform>(true))
        {
            string n=part.name;bool animate=mode==0&&n=="Change"||mode==1&&n.StartsWith("Commit",StringComparison.Ordinal)||mode==2&&n=="Branch rail"||mode==3&&(n=="Merge commit"||n=="Conflict marker")||mode==4&&n=="Pull request";
            if(animate)selected.Add(part);
        }
        animatedParts=selected.ToArray();animationBasePositions=new Vector3[animatedParts.Length];animationBaseScales=new Vector3[animatedParts.Length];animationBaseRotations=new Quaternion[animatedParts.Length];
        for(int i=0;i<animatedParts.Length;i++){animationBasePositions[i]=animatedParts[i].localPosition;animationBaseScales[i]=animatedParts[i].localScale;animationBaseRotations[i]=animatedParts[i].localRotation;}
    }
    private void AnimateModel()
    {
        if(!activeModel||animatedParts.Length==0)return;animationClock+=Time.deltaTime;
        for(int i=0;i<animatedParts.Length;i++)
        {
            var part=animatedParts[i];if(!part)continue;float wave=Mathf.Sin(animationClock*2.4f+i*.8f);part.localPosition=animationBasePositions[i];part.localScale=animationBaseScales[i];part.localRotation=animationBaseRotations[i];
            if(animationMode==0){part.localPosition+=Vector3.up*(.10f+wave*.08f);part.localRotation*=Quaternion.Euler(0,0,wave*12f);}
            else if(animationMode==1){part.localPosition+=Vector3.up*(.06f+wave*.06f);part.localScale*=1f+wave*.1f;}
            else if(animationMode==2){var size=animationBaseScales[i];size.y*=1f+wave*.35f;part.localScale=size;}
            else if(animationMode==3){if(part.name=="Merge commit"){part.localScale*=1f+wave*.14f;part.localPosition+=Vector3.up*(.04f+wave*.035f);}else part.localRotation*=Quaternion.Euler(0,0,wave*9f);}
            else if(animationMode==4){part.localPosition+=Vector3.up*(.08f+wave*.07f);part.localRotation*=Quaternion.Euler(0,wave*14f,0);}
        }
    }
    private void HandleTouch()
    {
        if(Input.touchCount==0){uiTouchIds.Clear();return;}if(!activeModel)return;
        if(Input.touchCount>=2)
        {
            var a=Input.GetTouch(0);var b=Input.GetTouch(1);
            foreach(var touch in new[]{a,b})if(touch.phase==TouchPhase.Began&&IsPointerOverUI(touch.position))uiTouchIds.Add(touch.fingerId);
            if(uiTouchIds.Contains(a.fingerId)||uiTouchIds.Contains(b.fingerId))return;
            float oldDistance=(a.position-a.deltaPosition-b.position+b.deltaPosition).magnitude;float newDistance=(a.position-b.position).magnitude;
            if(oldDistance>1f)activeModel.transform.localScale=Vector3.one*Mathf.Clamp(activeModel.transform.localScale.x*newDistance/oldDistance,.08f,.65f);
            gestureRotation=Quaternion.AngleAxis((a.deltaPosition.x+b.deltaPosition.x)*.12f,Vector3.up)*gestureRotation;return;
        }
        Touch t=Input.GetTouch(0);
        if(t.phase==TouchPhase.Began&&IsPointerOverUI(t.position)){uiTouchIds.Add(t.fingerId);return;}
        if(uiTouchIds.Contains(t.fingerId)){if(t.phase==TouchPhase.Ended||t.phase==TouchPhase.Canceled)uiTouchIds.Remove(t.fingerId);return;}
        if(t.phase==TouchPhase.Began)
        {
            bool hasPlane=raycaster&&raycaster.Raycast(t.position,Hits,TrackableType.PlaneWithinPolygon);
            if(!modelPlaced&&hasPlane){PlaceModelOnPlane(Hits[0].pose);return;}
            if(modelPlaced&&TrySelectModelPart(t.position))return;
            if(hasPlane){PlaceModelOnPlane(Hits[0].pose);return;}
            if(!modelPlaced&&Camera.main)activeModel.transform.position=Camera.main.transform.position+Camera.main.transform.forward*1.25f+Camera.main.transform.up*.35f;
        }
        else if(t.phase==TouchPhase.Moved&&modelPlaced&&raycaster&&raycaster.Raycast(t.position,Hits,TrackableType.PlaneWithinPolygon))PlaceModelOnPlane(Hits[0].pose);
    }
    private bool IsPointerOverUI(Vector2 position)
    {
        var es=EventSystem.current;if(!es)return false;if(uiPointerData==null||uiEventSystem!=es){uiEventSystem=es;uiPointerData=new PointerEventData(es);}
        uiPointerData.position=position;uiRaycastResults.Clear();es.RaycastAll(uiPointerData,uiRaycastResults);return uiRaycastResults.Count>0;
    }
    private bool TrySelectModelPart(Vector2 position)
    {
        if(!Camera.main)return false;var ray=Camera.main.ScreenPointToRay(position);
        if(!Physics.Raycast(ray,out var hit,10f)||!(hit.transform==activeModel.transform||hit.transform.IsChildOf(activeModel.transform)))return false;
        statusText.text="Selected: "+hit.collider.gameObject.name+"  •  "+lessons[module].steps[step].cue;statusMessageUntil=Time.time+2.5f;
        if(step==lessons[module].steps.Length-1){string[] targets={"Change","Commit","Branch rail","Conflict marker","Pull request"};if(hit.collider.gameObject.name.StartsWith(targets[module],StringComparison.OrdinalIgnoreCase)){challengeDone=true;statusText.text="Challenge complete!  •  "+lessons[module].objective;statusMessageUntil=Time.time+5f;}}
        return true;
    }
    private void PlaceModelOnPlane(Pose pose)
    {
        activeModel.transform.SetPositionAndRotation(pose.position,pose.rotation);placementRotation=pose.rotation;
        Vector3 normal=pose.rotation*Vector3.up;float lowest=float.PositiveInfinity;
        foreach(var renderer in activeModel.GetComponentsInChildren<Renderer>())
        {
            Bounds b=renderer.bounds;Vector3 e=b.extents;float radius=Mathf.Abs(normal.x)*e.x+Mathf.Abs(normal.y)*e.y+Mathf.Abs(normal.z)*e.z;
            lowest=Mathf.Min(lowest,Vector3.Dot(b.center-pose.position,normal)-radius);
        }
        if(!float.IsPositiveInfinity(lowest))activeModel.transform.position+=normal*(Mathf.Max(0f,-lowest)+.005f);modelPlaced=true;
    }
    private void ClearModel(){if(activeModel)Destroy(activeModel);foreach(var g in spawned)if(g)Destroy(g);foreach(var m in modelMaterials)if(m)Destroy(m);spawned.Clear();modelMaterials.Clear();activeModel=null;}
    private GameObject Cube(Transform p,string n,Vector3 pos,Vector3 scale,Material m){var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=n;g.transform.SetParent(p,false);g.transform.localPosition=pos;g.transform.localScale=scale;g.GetComponent<Renderer>().sharedMaterial=m;return g;}
    private GameObject Sphere(Transform p,string n,Vector3 pos,float size,Material m){var g=GameObject.CreatePrimitive(PrimitiveType.Sphere);g.name=n;g.transform.SetParent(p,false);g.transform.localPosition=pos;g.transform.localScale=Vector3.one*size;g.GetComponent<Renderer>().sharedMaterial=m;return g;}
    private void Connector(Transform p,Vector3 a,Vector3 b,Material m){var g=Cube(p,"History connector",(a+b)*.5f,new Vector3(Vector3.Distance(a,b),.055f,.055f),m);g.transform.localRotation=Quaternion.FromToRotation(Vector3.right,b-a);}
    private void MakeLabel(Transform p,string text,Vector3 pos,Material m){var g=new GameObject("Model label",typeof(TextMesh));g.transform.SetParent(p,false);g.transform.localPosition=pos;var tm=g.GetComponent<TextMesh>();tm.text=text;tm.fontSize=42;tm.characterSize=.07f;tm.anchor=TextAnchor.MiddleCenter;tm.color=Color.white;}
    private static Step S(string t,string b,string c,string q)=>new Step{title=t,body=b,command=c,cue=q};
    private GameObject Panel(Transform parent,string n,Color color,Vector2 min,Vector2 max){var g=new GameObject(n,typeof(RectTransform),typeof(Image));g.transform.SetParent(parent,false);var r=(RectTransform)g.transform;r.anchorMin=min;r.anchorMax=max;r.offsetMin=Vector2.zero;r.offsetMax=Vector2.zero;g.GetComponent<Image>().color=color;return g;}
    private TextMeshProUGUI Label(Transform p,string value,int size,Color color,Vector2 min,Vector2 max,TextAlignmentOptions align){var g=new GameObject("Text",typeof(RectTransform),typeof(TextMeshProUGUI));g.transform.SetParent(p,false);var r=(RectTransform)g.transform;r.anchorMin=min;r.anchorMax=max;r.offsetMin=Vector2.zero;r.offsetMax=Vector2.zero;var t=g.GetComponent<TextMeshProUGUI>();t.text=value;t.fontSize=size;t.color=color;t.alignment=align;t.textWrappingMode=TextWrappingModes.Normal;return t;}
    private Button Button(Transform p,string text,Vector2 min,Vector2 max,UnityEngine.Events.UnityAction action){var g=Panel(p,"Button",new Color(.10f,.17f,.27f),min,max);var b=g.AddComponent<Button>();var cb=b.colors;cb.highlightedColor=cyan;cb.pressedColor=mint;b.colors=cb;b.onClick.AddListener(action);var t=Label(g.transform,text,20,Color.white,Vector2.zero,Vector2.one,TextAlignmentOptions.Center);t.margin=new Vector4(8,4,8,4);return b;}
}
