/************************************************************/
/* Author: Dayton Hoban */
/* Major: Computer Science */
/* Creation Date: October 29, 2026 */
/* Due Date: October 30, 2026 */
/* Course: CPSC 328 */
/* Professor Name: Prof Jackslitch */
/* Assignment: Solo Project */
/* Filename: WinScreen.cs */
/* Last Modified: October 31, 2026 */
/* Version: v 0.5.0.0 */
/* Purpose: Handles the victoru portal */
/***********************************************************/

using Godot;
using System;
using System.Reflection.Metadata;

public partial class VictoryPortal : Area2D
{
	/*************************************************************************/
	/* */
	/* Function name: OnVictoryPortalEntered */
	/* Description: Ran whenever portal is entered */
	/* Parameters: Node2D body - the object that entered the portal */
	/* Return Value: none */
	/* */
	/************************************************************************/
    public void OnVictoryPortalEntered(Node2D body)
	{
		GlobalVariables.GameWon = true;
	}
}
