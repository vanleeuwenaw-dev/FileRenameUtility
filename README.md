# File Rename Utility

## **By Anthony van Leeuwen** 

### **2/14/2026** 

# What Does the File Rename Utility Do?

The File Rename Utility was specifically designed to assist genealogy researchers.  These researchers when accessing family history archives will download files or copy and save information displayed in their browser.  The researcher will typically download hundreds if not thousands of files and rarely take the time to name the files in a uniform and descriptive manner resulting in confusion as to which file to link to a leaf in a family tree program like Family Tree Maker.  Therefore, renaming files in a uniform and consistent and descriptive manner is essential for the genealogy researchers.

In addition, to renaming the file, the utility allows the user to identify the participants identified in the source records and saves that information in an xml log file.

# Purpose of the Application

## Tools To Support Genealogical Research

The File Rename Utility was specifically designed to assist genealogy researchers.  These researchers when accessing family history archives will download files or copy and save information displayed in their browser.  This includes birth, baptism, marriage, death, burial, photo, and other records.  These files are in a variety of formats from just simple TEXT files, PDF files, HTML files, XPS files, DOCX files, RTF files, XML files, and a variety of graphic files including TIFF, BMP, JPG, and PNG files.  The researcher will typically download hundreds if not thousands of files and rarely take the time to name the files in a uniform and descriptive manner resulting in confusion as to which file to link to a leaf in a family tree program.  Contributing to the confusion is the fact that families will often name children after parents, grandparents, or aunts and uncles.  Therefore, renaming files is a uniform and consistent and descriptive manner is essential for the genealogy researchers.

In addition, the application provides a form allowing additional information to be entered into the application and saved to an XML Log file.  The names of in-laws and witnesses often provide clues to other extended family members.

## Genealogical Source Records

The Genealogical Source Records contain genealogical information such as birth, baptism, marriage, death, burial, other, and photo records.  Each record contains an even date, an individual’s name, father and mother’s name and the names of witnesses.  For each individual named, their ages, birthplace, and occupation are normally listed. 

## Record Codes

Each of the genealogical source record types can be identified by a two-character code.  These codes are defined in Table 1:

Table 1.  Source Record Codes

| No. | Event Type | Source Event Type Code |
| --- | --- | --- |
| 1 | Birth Record | “BI” |
| 2 | Baptism Record | “BP” |
| 3 | Burial Record | “BU” |
| 4 | Death Record | “DR” |
| 5 | Marriage Record | “MR” |
| 6 | Other Record | “OR” |
| 7 | Photo Record | “PH” |

## Record Structure

The record structure for each of the record or event types consists of an event date and the names, age, birth date, and occupation for up to seven people.  The roles for the seven people or person-1 through person-7 are shown for the first five record types in Table 2 below.  The last two have just 7 person-1 through person-7 entries with no roles defined.

Table 2.  Record Structure and Roles

| Person No. | Birth | Baptism | Burial | Death | Marriage |
| --- | --- | --- | --- | --- | --- |
| 1 | Child | Child | Decedent | Decedent | Groom |
| 2 | Father | Father | Spouse | Spouse | Bride |
| 3 | Mother | Mother | Father | Father | Father/Groom |
| 4 | Witness #1 | Witness #1 | Mother | Mother | Mother/Groom |
| 5 | Witness #2 | Witness #2 | Person 5 | Person 5 | Father/Bride |
| 6 | Witness #3 | Witness #3 | Person 6 | Person 6 | Mother/Bride |
| 7 | Witness #4 | Witness #4 | Person 7 | Person 7 | Other |

## Rename Files to a Standardized File Names

Using information in the source record, a standardized file name would be formed from the following information:

1.      Record or Event Type

2.      Event Date

3.      Person #1

4.      Person #2

5.      Copy Number e.g. “(n)” where n = 1, 2, 3, etc.

6.      File Extension

A standardized file name is composed of the items in the above list.  Person #2 , Item 4, and Copy Number, item #5, are optional denoted by braces “{}”.  These optional elements are only used if required.  The form of the standardized filename is as follows:

                <Record Type>\_<Event Date>\_<Person #1>{\_&\_<Person #2>}\_{(n)}.<File Extension>

The exact filename would depend on the record type.  Examples of each record type are as follows:

Birth:                                  BI\_10\_11\_1861\_Arie\_Westerduin.txt

Baptism                           BP\_4\_18\_1748\_Nicolaas\_Swaan.jpg

Marriage:                         MR\_4\_5\_1664\_Adriaen\_Corsz\_Van\_Leeuwen\_&\_Maertjen\_Corms\_Van\_Esch.jpg

Death:                               DR\_5\_18\_1815\_Arie\_van\_Leeuwen.htm

Burial:                                BR\_6\_24\_1758\_Engelbertus\_Ariensz\_van\_Leeuwen.png

Photo:                               PH\_1888\_Arie\_ Van\_Leeuwen.jpg

Other:                                OR\_1\_8\_1735\_Cornelius\_van\_Leeuwen.docx

As you can see the renamed files are more descriptive of the file contents.  The first two letters represent the type of event, followed by the date of the event, the name of the individual or in case of a marriage record (MR) the names of the groom and bride, and an optional copy number to prevent file name duplicates from similar records.

How does the application work?  Refer to figure 1, a block diagram of the File Rename Utility.  The **Source Directory** represents the folder where the genealogy researcher or user saves the files copied or saved from the archives.  The **Destination Directory** is the area where the files are copied or moved after being renamed.  Information is saved to a _log file_ and placed in the **Destination Directory**.  The user selects the file; the file is displayed in a file viewer allowing the user to manually enter the data into the File Rename Utility **_Data Entry Form_**. 

After the user finishes the task of data entry, the user presses the **Generate File Name** button to generate a file name.  The generated file name is displayed to the user in a textbox.  If the file name looks **OK** the user presses either the **Rename & Copy** button to rename and copy the file to the Destination Directory.  These two options are provided giving the user some flexibility in the event multiple copies of the file are needed. 

Note that the goal of the program is to remove the files from the Source directory and move the renamed files to the destination directory.  That way the user does not have to repeat reviewing files that have already been processed.

## Collect And Save Record Data In

# Application

## File Rename Utility Functionality

The File Rename Utility contains both a Setup Form and Data Entry form.  The Setup Form is designed to enter folder and file names that are saved as settings that are loaded at application startup.  The Data Entry Form is used to enter data used to generate a filename and data stored in a Log File.

## Data Collection Functionality

The data entry form allows the use to enter the data from the source record displayed in the file viewer.  The data on the form is used to generate a standardized filename, and all of the data is recorded in an XML record in the Log File. 

## XML Log File

An XML Log File records data entered into the data entry form as an XML record in the Log File.  The record can be retrieved by the user for additional information related to the person of interest (i.e. person #1). 

# Directory Setup Tab

The Directory Setup Tab screen shot is displayed in Figure 2.

Figure 2 File Rename Utility Setup Tab

## Application Properties and Settings

The File Rename Utility uses property settings to store and retain values for the Source Directory, Target Directory, Log File Directory, Log File Name, Processed File Log File Name, and the Is First Run Flag.

### Source Directory

The Source Directory is the name of the folder containing the files to rename and collect genealogical information from.

### Target Directory

The Target Directory is the name of the folder where the renamed files would be copied.

### Log File Directory

The Log File Directory is the name of the folder where the log file and the Processed Log Files are located.

### Log File Name

The name of the Log File is located in the Log File Directory.  The Log file contains the XML data generated from the filled form and the genealogical data recorded by the user.

### Processed Files

Once a file is processed, the file path is appended to the Processed Files text file. If a file is listed in the Processed Files text file, that file is skipped by the Next File button on the main form.

### Is First Run Flag

The Is First Run Flag is a Boolean flag than when **true** causes the “user.config” file to be written to the user’s AppData folder to save the settings properties.  The routine to write the user settings into the user’s AppData folder runs only once.

## Directory Setup Controls

### Source Directory Textbox

Textbox containing the name of the Source Directory.

### Source Directory Ellipsis Button

The Source Directory Ellipsis Button launches the Folder Browser dialog allowing the user to select the source folder.

### Target Directory Textbox

Textbox containing the name of the Target Directory.

### Target Directory Ellipsis Button

The Target Directory Ellipsis Button launches the Folder Browser dialog allowing the user to select the target folder.

### Log File Directory Textbox

Textbox containing the name of the Log File Directory.

### Log File Directory Ellipsis Button

The Log File Directory Ellipsis Button launches the Folder Browser dialog allowing the user to select the log file folder.

### Log File Name Textbox

Textbox containing the name of the Log File.

### Log File Name Ellipsis Button

The Log File Name Ellipsis Button launches the Open File dialog allowing the user to select the name of the log file.

### Processed Files Textbox

The textbox contains the file name of the Processed Files file.

### Processed Files Ellipsis Button

The Processed Files Ellipsis Button launches the Open File dialog allowing the user to select the name of the processed files file.

### Save Settings Button

The Save Settings Button causes the settings to be checked and saved in the user.config file.

# Data Entry Tab

The Data Entry Tab is shown in Figure 3.

Figure 3 File Rename Utility Data Entry Tab

## Data Entry Tab Controls

The Data Entry Tab contains controls for selecting the next file, view the file, entering data from the record, generating a file name, saving and copying the renamed file to the destination directory.

### Source File Name Textbox

A textbox containing the name of the current file to view and process.

### View Button

The View Button brings up one of five different viewers depending on the file extension and file type.

### Get File Ellipsis Button

Normally the file is select based on the Next File button; However, the Ellipsis button provides a means of manually selecting the file from the Source Directory.

### Event Date

Date of the Event.

### Person Entries

Each Person Entry consists of a person’s first name, middle name, last name, Age, birthplace, Occupation. 

#### First Name

First Name of an individual.

#### Middle Name

Middle Name of an individual.

#### Last Name

Last Name of an individual.

#### Age

Age of an individual.

#### Birth Place

Birthplace of an individual.

#### Occupation

Occupation of an individual.

### Target File Name

Name of the renamed file.

### Next File Button

Loads the next file.  Files already processed are omitted.

### Generate File Name

Button when pressed creates a standardized file name from the information entered on the form.  If the minimal information is not entered on the form, a message box is displayed identifying the missing data.

### Rename & Copy

The Rename & Copy Button results in renaming the original file to the standardized name and copy it to the target folder.

### Close Form

The Close Form button closes the File Rename Form.

## Status Bar.

The status bar displays the number of file name records loaded, the File Rename Utility version, and the license information.

# XML Log File

The XML Log File contains the data entered into the form for each file renamed and copied to the

## XML File Format

The Log File Format is in XML format.  The following sample of a single record, a birth record just to show the complexity of the log file.

```javascript
<geneology-record>

<birth>

<event-date>01/14/1756</event-date>

<person role="Child">

<first-name>Arij</first-name>

<middle-name>Engel</middle-name>

<last-name>Van Dam</last-name>

<birth-place>Nootdorp</birth-place>

<age> </age>

<occupation> </occupation>

</person>

<file-name>E:\\Geneology\_Target\\BI\_01\_14\_1756\_Arij\_Engel\_Van\_Dam.pdf</file-name>

</birth>

<death>

<event-date>11/12/1827</event-date>

<person role="Decedent">

<first-name>Cornelia</first-name>

<middle-name> </middle-name>

<last-name>Van Leeuwen</last-name>

<birth-place> </birth-place>

<age>84</age>

<occupation> </occupation>

</person>

<person role="Spouse">

<first-name>Simon</first-name>

<middle-name> </middle-name>

<last-name>Van Wijk</last-name>

<birth-place> </birth-place>

<age> </age>

<occupation> </occupation>

</person>

<person role="Father">

<first-name>Arij</first-name>

<middle-name> </middle-name>

<last-name>Van Leeuwen</last-name>

<birth-place> </birth-place>

<age> </age>

<occupation> </occupation>

</person>

<person role="Mother">

<first-name>Ariaantje</first-name>

<middle-name> </middle-name>

<last-name>Van Dam</last-name>

<birth-place> </birth-place>

<age> </age>

<occupation> </occupation>

</person>

<file-name>E:\\Geneology\_Target\\DR\_11\_12\_1827\_Cornelia\_Van\_Leeuwen.pdf</file-name>

</death>

<marriage>

<event-date>04/20/1822</event-date>

<person role="Groom">

<first-name>Arie</first-name>

<middle-name> </middle-name>

<last-name>Van Leeuwen</last-name>

<birth-place>Loosduinen, Netherlands</birth-place>

<age>35</age>

<occupation> </occupation>

</person>

<person role="Bride">

<first-name>Maria</first-name>

<middle-name> </middle-name>

<last-name>Ammerlaan</last-name>

<birth-place>Vrijenban, Netherlands</birth-place>

<age>36</age>

<occupation> </occupation>

</person>

<person role="Father/Groom">

<first-name>Engel</first-name>

<middle-name> </middle-name>

<last-name>Van Leeuwen</last-name>

<birth-place> </birth-place>

<age> </age>

<occupation> </occupation>

</person>

<person role="Mother/Groom">

<first-name>Marijtje</first-name>

<middle-name> </middle-name>

<last-name>Van Heiningen</last-name>

<birth-place> </birth-place>

<age> </age>

<occupation> </occupation>

</person>

<person role="Father/Bride">

<first-name>Petrus</first-name>

<middle-name> </middle-name>

<last-name>Ammerlaan</last-name>

<birth-place> </birth-place>

<age> </age>

<occupation> </occupation>

</person>

<person role="Mother/Bride">

<first-name>Cornelia</first-name>

<middle-name> </middle-name>

<last-name>Reijgersberg</last-name>

<birth-place> </birth-place>

<age> </age>

<occupation> </occupation>

</person>

<file-name>E:\\Geneology\_Target\\MR\_04\_20\_1822\_Arie\_Van\_Leeuwen\_&\_Maria\_Ammerlaan.pdf</file-name>

</marriage>

</geneology-record>
```javascript