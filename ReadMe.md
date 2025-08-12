# Seven Segment Character Designer

A small utility to design characters on seven segment displays, by mapping each character to a set of lit segments.  
The set of lit segments are packed into a 7-bit value which can be used by an embedded C program when driving the display modules.

![Application](screenshot.png)

# Usage
 - Click on each segment to toggle it between the on and off state
 - If the dropdown list is empty, you need to add a new character to the list using the textbox and Add to List button.
 - If you change the selection of lit segments for an existing item, you need to click Set button to apply it before selecting a different character in the dropdown list.
 - Selecting characters from the dropdown list shows their seven segment representation, overwriting whatever was there before.
 - Characters may be removed from the list by selecting them in the dropdown list and clicking the Remove From List button.

## File - Save
Saves the current list of characters and segment maps to a text file in a form which this program can open.  
You always get to choose the filename so there is no separate Save As menu item.

## File - Open
Opens a previously saved list of characters and segment maps.

## File - Export .h
Exports the list of characters and segment maps as elements in a C struct which can be pasted into your structure in your c or h file. Note that it does not create a complete compilable h file because it leaves the name of the struct up to the user.  

The list assumes the following structure definition  
```
typedef struct segmentLUT_t
{
	char ch;
	uint8_t segs;
} segmentLUT_t;

static const segmentLUT_t segmentLUT[] = {
    //contents of export goes here, eg:
    {"0", 63},  //etc
};
```
By default, the segment G is in the most significant bit and segment A is in the least significant bit, but this can be swapped using the "Export Segment G as MSB" checkbox before clicking File - Export.

## File "zerotonine.txt"
Contains segment definitions for "0" to "9" only, in that order. Uses the standard rather than the alternative forms as per [wiki](https://en.wikipedia.org/wiki/Seven-segment_display#Decimal).

## File "fullalphanumeric.txt"
Contains segment definitions for upper and lower case characters listed at [the wikipedia page](https://en.wikipedia.org/wiki/Seven-segment_display#Letters)

# Installation
No installer is provided because the program consists of a single [executable](/SevenSegmentChar/bin/Release/net9.0=windows/SevenSegmentChar.exe) which has no dependencies other than what is standard on a Windows 11 installation. You might need to [download](https://dotnet.microsoft.com/en-us/download) the .NET 9.0 libraries from Microsoft if they are not already on your machine.

# Source Code  
Written in C# as a WinForms application using .NET 9.0 in Visual Studio 2022. No third party components are used.

## User Control "7Segment.cs"
Can be used in other C# projects as a User Control.  
Containing form can set the segment on colour, off colour and which segments are lit.  
An event is generated when the segments are changed with mouse clicks so that the form code can read the bool array of segment states.  
The segments are drawn using code derived from https://github.com/AleksandraTe/7_segment/blob/master/7_SEG/7_SEG/7segment.cs  
