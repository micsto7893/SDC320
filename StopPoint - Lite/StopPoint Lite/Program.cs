/*******************************************************************
 * Name: Michael Stoller
 * Date: 12/6/2026
 * Assignment: 4.6 Project
 *
 * Main application class. 
 *******************************************************************/

using StopPointLite.Data;
using StopPointLite.UI;

var repository = new TripRepository();
var menu = new ConsoleMenu(repository);
menu.Run();
