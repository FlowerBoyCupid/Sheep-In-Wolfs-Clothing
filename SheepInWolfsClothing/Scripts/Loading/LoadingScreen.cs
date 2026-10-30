/************************************************************/
/* Author: Prof. Jackslitch */
/* Due Date: October 30, 2026 */
/* Course: CPSC 328 */
/* Professor Name: Prof Jackslitch */
/* Assignment: Solo Project */
/* Filename: LoadingScreen.cs */
/* Purpose: Handles the loading screen between scenes and
its animation. */
/***********************************************************/

using Godot;
using System;

public partial class LoadingScreen : CanvasLayer
{
    [Signal]
    public delegate void FadedOutEventHandler();
    [Signal]
    public delegate void FadedInEventHandler();

    private string _loadingScene;

    [Export]
    public AnimationPlayer screenAnimator;

    /*************************************************************************/
	/* */
	/* Function name: _Ready */
	/* Description: Ran upon instatation of the object. */
	/* Parameters: none */
	/* Return Value: none */
	/* */
	/************************************************************************/
    public override void _Ready()
	{
        this.Visible = false;

        screenAnimator.AnimationFinished += OnFadingFinish;
    }

    /*************************************************************************/
	/* */
	/* Function name: FadeIn */
	/* Description: Performs fade in animation for the loading screen. */
	/* Parameters: none */
	/* Return Value: none */
	/* */
	/************************************************************************/
    public void FadeIn()
    {
        this.Visible = true;
        screenAnimator.Play("FadeIn");
    }

    /*************************************************************************/
	/* */
	/* Function name: FadeOut */
	/* Description: Performs fade out animation for the loading screen. */
	/* Parameters: none */
	/* Return Value: none */
	/* */
	/************************************************************************/
    public void FadeOut()
    {
        screenAnimator.Play("FadeOut");
    }

    /*************************************************************************/
	/* */
	/* Function name: OnFadingFinish */
	/* Description: Ran upon finishing of either of the phases of fading. */
	/* Parameters: StringName finishedAnimation - the face animation that was
    finished. */
	/* Return Value: none */
	/* */
	/************************************************************************/
    public void OnFadingFinish(StringName finishedAnimation)
    {
        if (finishedAnimation == "FadeIn")
        {
            EmitSignal(SignalName.FadedIn);
        }
        else if (finishedAnimation == "FadeOut")
        {
            EmitSignal(SignalName.FadedOut);

            this.Visible = false;
        }
    }
}
