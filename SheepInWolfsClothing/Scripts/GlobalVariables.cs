/************************************************************/
/* Author: Dayton Hoban */
/* Major: Computer Science */
/* Creation Date: October 30, 2026 */
/* Due Date: October 30, 2026 */
/* Course: CPSC 328 */
/* Professor Name: Prof Jackslitch */
/* Assignment: Solo Project */
/* Filename: GlobalVariables.cs */
/* Last Modified: October 31, 2026 */
/* Version: 0.5.0.0 */
/* Previous Version: 0.4.0.0 */
/* Purpose: Global variables to be used throughout the game */
/* Version Changes: Added GameWon Variable. */
/***********************************************************/

using Godot;
using System;

public static class GlobalVariables
{
	public static float SFXVolume { get;  set; } = -1.0f;
	public static float MusicVolume { get; set; } = -1.0f;

	// Got idea from: https://forum.godotengine.org/t/sending-signals-to-other-scenes/95071/4
	// Author: fireside

	//! Probably isn't good practice but I couldn't find another way to do so easily
	public static bool GameWon { get; set; } = false;
}
