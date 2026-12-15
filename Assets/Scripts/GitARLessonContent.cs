using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Git AR/Lesson Content", fileName = "GitARLessonContent")]
public sealed class GitARLessonContent : ScriptableObject
{
    [Serializable] public sealed class StepData { public string title, explanation, command, interactionCue; }
    [Serializable] public sealed class ModuleData { public string title, objective, modelKey; public StepData[] steps; }
    [Serializable] public sealed class QuestionData { public string prompt; public string[] answers; [Range(0,3)] public int correctAnswer; }
    public ModuleData[] modules;
    [Tooltip("A 25-question bank used for both baseline and post-lesson assessment.")]
    public QuestionData[] questions;
}
