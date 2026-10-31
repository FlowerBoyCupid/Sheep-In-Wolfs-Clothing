/************************************************************/
/* Author: Prof. Jackslitch */
/* Modified by: Dayton Hoban */
/* Major: Computer Science */
/* Creation Date: October 30, 2026 */
/* Due Date: October 30, 2026 */
/* Course: CPSC 328 */
/* Professor Name: Prof Jackslitch */
/* Assignment: Solo Project */
/* Filename: OneshotAudio.cs */
/* Last Modified: October 30, 2026 */
/* Version: v 0.4.0.0 */
/* Purpose: Creates a one time audio. */
/***********************************************************/

using Godot;
using System;

public partial class OneshotAudio : AudioStreamPlayer
{
	/*************************************************************************/
	/* */
	/* Function name: InitializeObject */
	/* Description: Initializes a oneshot audio. */
	/* Parameters: AudioStream desiredAudio - audio to be played.
	string audioBus - title of the audio bus for the audio's volume to be
	based on. 
	string name - name of the object */
	/* Return Value: none */
	/* */
	/************************************************************************/
    public void InitializeObject(AudioStream desiredAudio, string audioBus, string name)
    {
        this.Stream = desiredAudio;
        this.Bus = audioBus;
		this.Name = name;

        this.Finished += TerminateObject;

		GD.Print(Name);

        this.Play();
    }

	/*************************************************************************/
	/* */
	/* Function name: TerminateObject */
	/* Description: Deletes the object. */
	/* Parameters: none */
	/* Return Value: none */
	/* */
	/************************************************************************/
    public void TerminateObject()
    { 
        this.QueueFree();
    }
}
