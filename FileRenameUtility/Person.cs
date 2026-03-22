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

namespace FileRenameUtility
{
    public class Person : IPerson
    {
        private string firstName;
        private string middleName;
        private string lastName;
        private string birthPlace;
        private string age;
        private string residence;
        private string occupation;
        private string role;

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the Person class.
        /// </summary>
        public Person()
        {
            this.firstName = string.Empty;
            this.middleName = string.Empty;
            this.lastName = string.Empty;
            this.birthPlace = string.Empty;
            this.age = string.Empty;
            this.occupation = string.Empty;
            this.residence = string.Empty;
            this.role = string.Empty;
        }

        /// <summary>
        /// Initializes a new instance of the Person class with the values specified in the
        /// </summary>
        /// <param name="pFirstName">Parameter to input first name of person</param>
        /// <param name="pMiddleName">Parameter to input middle name of person</param>
        /// <param name="pLastName">Parameter to input last name of person</param>
        /// <param name="pBirthPlace">Parameter to input birth place of the person</param>
        /// <param name="pAge">Parameter to input age of person</param>
        /// <param name="pOccupation">Parameter to input occupation of the person</param>
        /// <param name="pResidence">Parameter to input residence of the person</param>
        /// <param name="pRole">Parameter to input role of person</param>
        public Person(string pFirstName, string pMiddleName, string pLastName, string pBirthPlace, string pAge, string pOccupation, string pResidence, string pRole)
        {
            this.firstName = pFirstName;
            this.middleName = pMiddleName;
            this.lastName = pLastName;
            this.birthPlace = pBirthPlace;
            this.age = pAge;
            this.occupation = pOccupation;
            this.residence = pResidence;
            this.role = pRole;
        }

        #endregion Constructors

        #region Properties

        /// <summary>
        /// Gets or sets the first name
        /// </summary>
        public string FirstName
        {
            get { return this.firstName; }
            set { this.firstName = value; }
        }

        /// <summary>
        /// Gets or sets the middlename
        /// </summary>
        public string MiddleName
        {
            get { return this.middleName; }
            set { this.middleName = value; }
        }

        /// <summary>
        /// Gets or sets the last name
        /// </summary>
        public string LastName
        {
            get { return this.lastName; }
            set { this.lastName = value; }
        }

        /// <summary>
        /// Gets or sets the birth place
        /// </summary>
        public string BirthPlace
        {
            get { return this.birthPlace; }
            set { this.birthPlace = value; }
        }

        /// <summary>
        /// Gets or sets the age
        /// </summary>
        public string Age
        {
            get { return this.age; }
            set { this.age = value; }
        }

        /// <summary>
        /// Gets or sets the occupation
        /// </summary>
        public string Occupation
        {
            get { return this.occupation; }
            set { this.occupation = value; }
        }

        /// <summary>
        /// Gets or sets the residence
        /// </summary>
        public string Residence
        {
            get { return this.residence; }
            set { this.residence = value; }
        }

        /// <summary>
        /// Gets or sets the role
        /// </summary>
        public string Role
        {
            get { return this.role; }
            set { this.role = value; }
        }

        #endregion Properties

        #region Methods

        public bool IsValid()
        {
            return true;
        }

        /// <summary>
        /// IsEmpty returns a boolean value if data fields are empty.  The field person.Role is not counted.
        /// </summary>
        /// <returns>Returns true if all value fields are empty; false, otherwise</returns>
        public bool IsEmpty()
        {
            // empty string
            string emptyStr = string.Empty;

            // check that all fields are empty
            if (this.firstName == emptyStr && this.middleName == emptyStr && this.lastName == emptyStr && this.birthPlace == emptyStr && this.age == emptyStr && this.occupation == emptyStr && this.residence == emptyStr)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        #endregion Methods
    }
}