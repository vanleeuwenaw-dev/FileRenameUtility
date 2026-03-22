// --------------------------------
// Copyright 2020 Anthony van Leeuwen
//Licensed under the Apache License, Version 2.0 (the "License");
//you may not use this file except in compliance with the License.
//   You may obtain a copy of the License at
//
//       http://www.apache.org/licenses/LICENSE-2.0
//
//   Unless required by applicable law or agreed to in writing, software
//   distributed under the License is distributed on an "AS IS" BASIS,
//   WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
//   See the License for the specific language governing permissions and
//   limitations under the License.
// ---------------------------------
using System;
using System.Globalization;

namespace FileRenameUtility
{
    internal class Validation
    {
        /// <summary>
        /// Determines whether [is valid file] [the specified file name].
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>
        ///   <c>true</c> if [is valid file] [the specified file name]; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsValidFile(string fileName)
        {
            return System.IO.File.Exists(fileName);
        }

        /// <summary>
        /// Determines whether [is valid directory] [the specified directory path].
        /// </summary>
        /// <param name="directoryPath">The directory path.</param>
        /// <returns>
        ///   <c>true</c> if [is valid directory] [the specified directory path]; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsValidDirectory(string directoryPath)
        {
            return System.IO.Directory.Exists(directoryPath);
        }

        /// <summary>
        /// Determines whether [is valid number] [the specified input].
        /// </summary>
        /// <param name="input">The input.</param>
        /// <returns>
        ///   <c>true</c> if [is valid number] [the specified input]; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsValidNumber(string input)
        {
            return int.TryParse(input, out _);
        }

        /// <summary>
        /// Determines whether [is valid string] [the specified input].
        /// </summary>
        /// <param name="input">The input.</param>
        /// <returns>
        ///   <c>true</c> if [is valid string] [the specified input]; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsValidString(string input)
        {
            return !string.IsNullOrWhiteSpace(input);
        }

        /// <summary>
        /// Determine if Date String is an actual date
        /// Date format = MM/DD/YYYY or MM/YYYY
        /// </summary>
        /// <param name="date">String Date value</param>
        /// <returns>Returns true if date is valid; false if not.</returns>
        public bool ValidateDate(string date)
        {
            int year;
            int month = 1;
            int day = 1;
            bool isLeapYear;

            try
            {
                // Check if parameter is a non-null or empty string
                if (string.IsNullOrEmpty(date))
                {
                    return false;
                }

                // for US, alter to suit if splitting on hyphen, comma, etc.
                string[] dateParts = date.Split('/');

                // Check for YYYY or MM/YYYY or MM/DD/YYYY
                if (dateParts.Length == 1)
                {
                    year = Convert.ToInt32(dateParts[0], CultureInfo.CurrentCulture);
                }
                else if (dateParts.Length == 2)
                {
                    month = Convert.ToInt32(dateParts[0], CultureInfo.CurrentCulture);
                    year = Convert.ToInt32(dateParts[1], CultureInfo.CurrentCulture);
                }
                else if (dateParts.Length == 3)
                {
                    month = Convert.ToInt32(dateParts[0], CultureInfo.CurrentCulture);
                    day = Convert.ToInt32(dateParts[1], CultureInfo.CurrentCulture);
                    year = Convert.ToInt32(dateParts[2], CultureInfo.CurrentCulture);
                }
                else
                {
                    return false;
                }

                // Check value for month is valid
                if (month < 1 || month > 12)
                {
                    return false;
                }

                // Check value for day
                if (day < 1 || day > 31)
                {
                    return false;
                }

                if (((month == 4) || (month == 6) || (month == 9) || (month == 11)) && day == 31)
                {
                    return false;
                }

                if (month == 2)
                {
                    isLeapYear = (bool)((year % 4) == 0) && ((year % 100) != 0 || (year % 400 == 0));
                    if (day > 29 || ((day == 29) && !isLeapYear))
                    {
                        return false;
                    }
                }

                if (year < 0 || year > 2100)
                {
                    return false;
                }

                return true;
            }
            catch (System.ArgumentNullException)
            {
                // if a test date cannot be created, the
                // method will return false
                return false;
            }
            catch (System.FormatException)
            {
                return false;
            }
            catch (System.OverflowException)
            {
                return false;
            }
        }
    }
}

