/*******************************************************************
 * Name: Michael Stoller
 * Date: 11/29/2026
 * Assignment: 3.8 Project
 *
 * Main application class. 
 *******************************************************************/

using StopPointLite.Data;
using StopPointLite.UI;

var repository = new TripRepository();
var menu = new ConsoleMenu(repository);
menu.Run();
