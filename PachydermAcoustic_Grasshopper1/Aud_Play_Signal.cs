//'Pachyderm-Acoustic: Geometrical Acoustics for Rhinoceros (GPL)   
//' 
//'This file is part of Pachyderm-Acoustic. 
//' 
//'Copyright (c) 2008-2026, Open Research in Acoustical Science and Education, Inc. - a 501(c)3 nonprofit 
//'Pachyderm-Acoustic is free software; you can redistribute it and/or modify 
//'it under the terms of the GNU General Public License as published 
//'by the Free Software Foundation; either version 3 of the License, or 
//'(at your option) any later version. 
//'Pachyderm-Acoustic is distributed in the hope that it will be useful, 
//'but WITHOUT ANY WARRANTY; without even the implied warranty of 
//'MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the 
//'GNU General Public License for more details. 
//' 
//'You should have received a copy of the GNU General Public 
//'License along with Pachyderm-Acoustic; if not, write to the Free Software 
//'Foundation, Inc., 675 Mass Ave, Cambridge, MA 02139, USA. 

using System;
using System.Drawing;
using Pachyderm_Acoustic.Audio;
using Grasshopper.Kernel;

namespace PachydermGH
{
    public class Play_Signal : GH_Component
    {
        private readonly AudioPlayer player = new();

        /// <summary>
        /// Initializes a new instance of the MyComponent1 class.
        /// </summary>
        public Play_Signal()
            : base("Play Signal", "Play",
                "Plays an audio signal out loud.",
                "Acoustics", "Audio")
        {
        }

        /// <summary>
        /// Registers all the input parameters for this component.
        /// </summary>
        protected override void RegisterInputParams(GH_Component.GH_InputParamManager pManager)
        {
            pManager.AddTextParameter("Signal Path", "SP", "Path to a WAV file.", GH_ParamAccess.item);
            pManager.AddBooleanParameter("Play", "Play", "Play on solve. Set to false to stop.", GH_ParamAccess.item, true);
        }

        /// <summary>
        /// Registers all the output parameters for this component.
        /// </summary>
        protected override void RegisterOutputParams(GH_Component.GH_OutputParamManager pManager)
        {
        }

        /// <summary>
        /// This is the method that actually does the work.
        /// </summary>
        /// <param name="DA">The DA object is used to retrieve from inputs and store in outputs.</param>
        protected override void SolveInstance(IGH_DataAccess DA)
        {
            bool play = true;
            string path = null;
            if (!DA.GetData(1, ref play) || !play || !DA.GetData(0, ref path))
            {
                player.Stop();
                return;
            }
            try
            {
                player.Play(path);
            }
            catch (Exception error)
            {
                AddRuntimeMessage(GH_RuntimeMessageLevel.Error, error.Message);
            }
        }

        public override void RemovedFromDocument(GH_Document document)
        {
            player.Stop();
            base.RemovedFromDocument(document);
        }

        /// <summary>
        /// Provides an Icon for the component.
        /// </summary>
        protected override Bitmap Internal_Icon_24x24 => Properties.Resources.Auralization;
        //protected override System.Drawing.Bitmap Icon
        //{
        //    get
        //    {
        //        System.Drawing.Bitmap b = Properties.Resources.Auralization;
        //        b.MakeTransparent(System.Drawing.Color.White);
        //        return b;
        //    }
        //}

        /// <summary>
        /// Gets the unique ID for this component. Do not change this ID after release.
        /// </summary>
        public override Guid ComponentGuid
        {
            get { return new Guid("{6724C31B-F5A0-4AC8-845C-23F4BEBE802F}"); }
        }
    }
}