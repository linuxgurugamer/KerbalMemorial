using System;
using System.Collections.Generic;
using UnityEngine;
using static KerbalMemorial.RegisterToolbar;

namespace KerbalMemorial
{
    // A vessel part, not the IMGUI memorial wall. All plaques are derived from
    // the current save's ledger; the only persistent part data is its page.
    public sealed class ModuleMemorialWall : PartModule
    {
        private const string Prefix = "[KerbalMemorial] Wall part: ";

        [KSPField(isPersistant = true)]
        public int memorialPage = 0;

        [KSPField(guiActive = true, guiActiveEditor = true, guiName = "Memorial page")]
        public string pageDisplay = "Waiting for records";

        private MemorialPlaqueRenderer plaques;
        private ModulePartVariants variants;
        private bool started, failed;
        private float nextRefresh;
        private int pageCount = 1;

        public override void OnStart(StartState state)
        {
            base.OnStart(state);
            if ((!HighLogic.LoadedSceneIsEditor && !HighLogic.LoadedSceneIsFlight) || part == null)
                return;
            if (started)
                return;
            started = true;
            variants = part.FindModuleImplementing<ModulePartVariants>();
            plaques = new MemorialPlaqueRenderer(name => part.FindModelTransform(name));
            SetPageControls();
            nextRefresh = 0f;
        }

        [KSPEvent(guiActive = true, guiActiveEditor = true, guiName = "Previous memorial page")]
        public void PreviousPage()
        {
            memorialPage = Math.Max(0, memorialPage - 1);
            nextRefresh = 0f;
        }

        [KSPEvent(guiActive = true, guiActiveEditor = true, guiName = "Next memorial page")]
        public void NextPage()
        {
            memorialPage = Math.Min(pageCount - 1, memorialPage + 1);
            nextRefresh = 0f;
        }

        private void SetPageControls()
        {
            Events[nameof(PreviousPage)].guiActive = memorialPage > 0;
            Events[nameof(PreviousPage)].guiActiveEditor = memorialPage > 0;
            Events[nameof(NextPage)].guiActive = memorialPage + 1 < pageCount;
            Events[nameof(NextPage)].guiActiveEditor = memorialPage + 1 < pageCount;
        }

        private void Update()
        {
            if (!started || failed || part == null || Time.realtimeSinceStartup < nextRefresh)
                return;
            nextRefresh = Time.realtimeSinceStartup + 1f;
            if (KrashIntegration.IsSimulationActive)
                return;
            try
            {
                Refresh();
            }
            catch (Exception e)
            {
                // Leave the static wall intact if the runtime renderer fails.
                plaques.ClearSlots();
                failed = true;
                Events[nameof(PreviousPage)].guiActive = false;
                Events[nameof(PreviousPage)].guiActiveEditor = false;
                Events[nameof(NextPage)].guiActive = false;
                Events[nameof(NextPage)].guiActiveEditor = false;
                pageDisplay = "Plaques unavailable";
                Log.Warning(Prefix + e);
            }
        }

        private void Refresh()
        {
            CasualtyTracker tracker = CasualtyTracker.Instance;
            if (tracker == null || !tracker.IsReady)
            {
                plaques.ClearSlots();
                Events[nameof(PreviousPage)].guiActive = false;
                Events[nameof(PreviousPage)].guiActiveEditor = false;
                Events[nameof(NextPage)].guiActive = false;
                Events[nameof(NextPage)].guiActiveEditor = false;
                pageDisplay = "Waiting for records";
                return;
            }

            List<Casualty> records = Ledger.WallFatalities(tracker.VisibleRecords());
            pageCount = Ledger.WallPageCount(records.Count);
            memorialPage = Math.Max(0, Math.Min(pageCount - 1, memorialPage));
            SetPageControls();
            pageDisplay = (memorialPage + 1) + " / " + pageCount + " (" + records.Count + " fatalities)";
            bool industrial = variants != null && variants.SelectedVariant != null &&
                string.Equals(variants.SelectedVariant.Name, "Alternate", StringComparison.OrdinalIgnoreCase);
            plaques.Refresh(records, memorialPage, industrial);
        }

        public void OnDestroy()
        {
            if (plaques != null)
                plaques.Dispose();
        }
    }
}
