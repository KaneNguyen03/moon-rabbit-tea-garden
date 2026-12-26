using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using VuonTra.Game.UI;

namespace VuonTra.Core.Tests
{
    public partial class TextAndTouchSizeTests
    {
        static readonly string[] OpenGround =
        {
            "Garden/Content/Station am-tra", "Garden/Content/Station am-tra", "TabBar/Open Trạm",
            "TabBar/Open Nhiệm vụ", "TabBar/Open Thỏ", "Garden/Content/Station gio-la Front/Pad",
        };

        static readonly string[] InSheet =
        {
            null, null, "Sheet/Panel/Scroll/Content/Row gio-la/Buy",
            "Sheet/Panel/Quests/Content/Quest mo-2/Claim", "Sheet/Panel/Rabbits/Content/Summon/Button", null,
        };

        static readonly int[] OwnTab = { -1, -1, 0, 2, 3, -1 };

        void Settle()
        {
            Step(0.7f);
            Step(OneFrame);
        }

        void Learn(int step)
        {
            screen.ExitLayoutMode();
            screen.CloseSheet();
            screen.SelectStation(-1);
            runner.Init(Learner(step));
            screen.Refresh();
            screen.LookAt(screen.StationSpot(step == Tutorial.PlaceRabbit ? 1 : 0));
        }

        string LightAt() => screen.Guide.Target == null ? "nothing" : Path(screen.Guide.Target).Substring("Canvas/".Length);

        GameObject UnderTheFinger() => GardenTop(Frame.InverseTransformPoint(Guide.Find("Hand").position), Frame);

        void TapTheLight(string where)
        {
            RectTransform target = screen.Guide.Target;
            Assert.IsNotNull(target, where + ": the light points at nothing");
            GameObject hit = UnderTheFinger();
            Assert.IsNotNull(hit, where + ": nothing takes a tap at " + LightAt());
            Assert.IsTrue(hit.transform.IsChildOf(target), where + ": a tap on " + LightAt() + " lands on " + Path(hit.transform));
            ExecuteEvents.Execute(hit, new PointerEventData(null), ExecuteEvents.pointerClickHandler);
        }

        long Resting() => runner.State.Rabbits.Find(r => r.Station < 0).Id;

        void GuideCovers(string size, Texture2D picture, Texture2D hand, ICollection<string> found)
        {
            void Look(string control)
            {
                Settle();
                GuideLooks(Tutorial.PlaceRabbit, control, size, picture, hand, found);
            }

            Learn(Tutorial.PlaceRabbit);
            screen.Workers.Open(runner.Defs, runner.State, 1);
            Look("WorkerPicker/Card/Scroll/Content/Rabbit " + Resting() + "/Put");
            screen.Workers.Open(runner.Defs, runner.State, 0);
            Look("WorkerPicker/Card/Close");
            screen.Workers.Close();

            screen.OpenSheet(3);
            screen.Detail.Open(runner.Defs, runner.State, Resting());
            Look("RabbitSheet/Card/Close");
            screen.Picker.Open(runner.State, Resting(), ItemSlot.Hat);
            Look("Picker/Card/Close");
            screen.Picker.Close();
            screen.Detail.Close();

            screen.UpgradeAll.Open(runner.Defs, runner.State);
            Look("UpgradeAll/Card/Close");
            screen.UpgradeAll.Close();
            screen.CloseSheet();
            Settle();
        }

        [TestCase(1080f, 1920f)]
        [TestCase(1080f, 2400f)]
        [TestCase(1536f, 2048f)]
        public void The_Guide_Leads_From_The_Open_Rabbits_Sheet_To_The_Last_Step_By_Taps_On_Its_Light(float pixelsW, float pixelsH)
        {
            Build("vi", false, pixelsW, pixelsH);
            Learn(Tutorial.CallRabbit);
            screen.LookAt(screen.StationSpot(1));
            screen.OpenSheet(3);
            Settle();
            Assert.AreEqual(InSheet[Tutorial.CallRabbit], LightAt());
            TapTheLight("step 5");
            screen.Arrival.Close();
            Settle();
            Assert.AreEqual(Tutorial.PlaceRabbit, runner.State.TutorialStep);
            Assert.IsTrue(screen.SheetOpen, "the Rabbits sheet stays open after the call");

            Assert.AreEqual("Sheet/Panel/Bar/Close", LightAt(), "the pad is under the sheet: first the way out of it");
            TapTheLight("step 6, sheet open");
            Settle();
            Assert.IsFalse(screen.SheetOpen);
            Assert.AreEqual(OpenGround[Tutorial.PlaceRabbit], LightAt());
            TapTheLight("step 6, sheet closed");
            Settle();
            Assert.IsTrue(screen.Workers.IsOpen);
            Assert.AreEqual("WorkerPicker/Card/Scroll/Content/Rabbit " + Resting() + "/Put", LightAt());
            TapTheLight("step 6, choosing the rabbit");
            Settle();
            Assert.IsTrue(Tutorial.IsDone(runner.State), "the last tap on the light ends the guidance");
        }

        [Test]
        public void At_Every_Step_Taps_On_The_Light_Clear_Whatever_The_Player_Opened()
        {
            Build("vi", false, 1080f, 1920f);
            var opened = new List<(string Name, int Tab, Action Open)>();
            for (int tab = 0; tab < 4; tab++) opened.Add(("sheet " + tab, tab, () => { }));
            opened.Add(("rabbit detail", 3, () => screen.Detail.Open(runner.Defs, runner.State, runner.State.Rabbits[0].Id)));
            opened.Add(("item picker", 3, () =>
            {
                screen.Detail.Open(runner.Defs, runner.State, runner.State.Rabbits[0].Id);
                screen.Picker.Open(runner.State, runner.State.Rabbits[0].Id, ItemSlot.Hat);
            }));
            opened.Add(("upgrade all", 0, () => screen.UpgradeAll.Open(runner.Defs, runner.State)));
            opened.Add(("worker picker", -1, () => screen.Workers.Open(runner.Defs, runner.State, 0)));
            opened.Add(("away card", -1, () => screen.AwayCard.Open(new AwayReport { Paid = new BigNum(50), Seconds = 3600 }, runner.State)));
            opened.Add(("station card", -1, () => screen.SelectStation(2)));
            opened.Add(("arranging mode", -1, () => screen.EnterLayoutMode()));

            for (int step = 0; step < Tutorial.Steps; step++)
                foreach ((string name, int tab, Action open) in opened)
                {
                    Learn(step);
                    if (tab >= 0) screen.OpenSheet(tab);
                    open();
                    Settle();
                    string where = "step " + (step + 1) + ", " + name, wanted = tab >= 0 && tab == OwnTab[step] ? InSheet[step] : OpenGround[step];
                    for (int tap = 0; tap < 4 && LightAt() != wanted; tap++)
                    {
                        TapTheLight(where);
                        Settle();
                        if (!screen.SheetOpen) wanted = OpenGround[step];
                    }
                    Assert.AreEqual(wanted, LightAt(), where);
                    GameObject hit = UnderTheFinger();
                    Assert.IsNotNull(hit, where + ": nothing takes a tap at " + wanted);
                    string top = wanted.Substring(0, wanted.IndexOf('/'));
                    StringAssert.StartsWith("Canvas/" + top + "/", Path(hit.transform), where + ": something still covers " + wanted);
                }
        }

        [Test]
        public void The_Guide_Puts_Its_Light_Out_Under_The_Rename_Card()
        {
            Build("vi", false, 1080f, 1920f);
            Learn(Tutorial.PlaceRabbit);
            screen.OpenSheet(3);
            screen.Detail.Open(runner.Defs, runner.State, Resting());
            screen.Rename.Open(runner.State, Resting());
            Settle();
            Assert.IsNull(screen.Guide.Target);
            Assert.IsFalse(Guide.Find("Light").gameObject.activeSelf);
            Assert.IsTrue(Guide.Find("Plate").gameObject.activeInHierarchy, "the step's words stay");
            screen.Rename.Close();
            Settle();
            Assert.AreEqual("RabbitSheet/Card/Close", LightAt());
        }
    }
}
