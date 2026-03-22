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

using System.Drawing;

namespace imgViewer
{
    internal class SelectionArea
    {
        private bool mSselecting;
        private bool mHasSelection;
        private Rectangle mSelection = new Rectangle();

        public SelectionArea()
        {
        }

        #region Properties

        public bool HasSelection
        {
            get { return this.mHasSelection; }
            set { this.mHasSelection = value; }
        }

        public int Height
        {
            get { return this.mSelection.Height; }
            set { this.mSelection.Height = value; }
        }

        public bool IsEmpty
        {
            get { return this.mSelection.IsEmpty; }
        }

        public Point Location
        {
            get { return this.mSelection.Location; }
            set { this.mSelection.Location = value; }
        }

        public bool Selecting
        {
            get { return this.mSselecting; }
            set { this.mSselecting = value; }
        }

        public Rectangle Selection
        {
            get
            {
                return this.mSelection;
            }

            set
            {
                this.mSelection = value;
                this.mHasSelection = true;
            }
        }

        public Size Size
        {
            get { return this.mSelection.Size; }
            set { this.mSelection.Size = value; }
        }

        public int Width
        {
            get { return this.mSelection.Width; }
            set { this.mSelection.Width = value; }
        }

        public int X
        {
            get { return this.mSelection.X; }
            set { this.mSelection.X = value; }
        }

        public int Y
        {
            get { return this.mSelection.Y; }
            set { this.mSelection.Y = value; }
        }

        #endregion Properties

        #region Methods

        public void Clear()
        {
            this.mSelection.Height = 0;
            this.mSelection.Width = 0;
            this.mSelection.X = 0;
            this.mSelection.Y = 0;
            this.mHasSelection = false;
            this.mSselecting = false;
        }

        public bool IsValid()
        {
            if (this.mSelection.Width > 0 && this.mSelection.Height > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Validate() validates the selection area is withing the size of
        /// the image thereby preventing memory errors.
        /// </summary>
        /// <param name="imgSize">The size of the image.</param>
        public void Validate(Size imgSize)
        {
            // if the X or Y coordinate is less than zero set it to zero
            if (this.mSelection.X < 0)
            {
                this.mSelection.X = 0;
            }

            if (this.mSelection.Y < 0)
            {
                this.mSelection.Y = 0;
            }

            if ((this.mSelection.Width + this.mSelection.X) > imgSize.Width)
            {
                this.mSelection.Width = imgSize.Width - this.mSelection.X - 1;
            }

            if ((this.mSelection.Height + this.mSelection.Y) > imgSize.Height)
            {
                this.mSelection.Height = imgSize.Height - this.mSelection.Y - 1;
            }
        }

        #endregion Methods
    }
}