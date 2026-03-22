// --------------------------------
// Copyright 2020 Anthony van Leeuwen
//Licensed under the Apache License, Version 2.0 (the "License");
//you may not use this file except in compliance with the License.
//   You may obtain a copy of the License at

//       http://www.apache.org/licenses/LICENSE-2.0

//   Unless required by applicable law or agreed to in writing, software
//   distributed under the License is distributed on an "AS IS" BASIS,
//   WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
//   See the License for the specific language governing permissions and
//   limitations under the License.
// ---------------------------------

using System.Collections;
using System.Collections.Generic;

namespace FileRenameUtility
{
    public class PersonCollection : IEnumerator, IEnumerable
    {
        private List<Person> personList = new List<Person>();
        private int currentIndex;

        public PersonCollection()
        {
            this.currentIndex = -1;
        }

        public int Count
        {
            get { return this.personList.Count; }
        }

        public object Current
        {
            get { return this.personList[this.currentIndex]; }
        }

        public List<Person> GetPersonList()
        {
            return this.personList;
        }

        public void AddPerson(Person item)
        {
            this.personList.Add(item);
        }

        public Person GetPerson(int position)
        {
            return this.personList[position];
        }

        public void RemovePersonAt(int position)
        {
            this.personList.RemoveAt(position);
        }

        public IEnumerator GetEnumerator()
        {
            return (IEnumerator)this;
        }

        public bool MoveNext()
        {
            this.currentIndex++;
            return this.currentIndex < this.personList.Count;
        }

        public void Reset()
        {
            this.currentIndex = -1;
        }
    }
}