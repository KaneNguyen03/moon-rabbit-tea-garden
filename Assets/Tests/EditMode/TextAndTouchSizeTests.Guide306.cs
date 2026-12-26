using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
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

        static bool ClearOfTheSheet(float pixelsW, float pixelsH) => pixelsH / pixelsW < 1.5f;

        string LightAt() => screen.Guide.Target == null ? "nothing" : Path(screen.Guide.Target).Substring("Canvas/".Length);

        GameObject UnderTheFinger() => GardenTop(Frame.InverseTransformPoint(Guide.Find("Hand").position), Frame);

        GameObject CheckTheLightIsOnTop(string where)
        {
            RectTransform target = screen.Guide.Target;
            Assert.IsNotNull(target, where + ": the light points at nothing");
            GameObject hit = UnderTheFinger();
            Assert.IsNotNull(hit, where + ": nothing takes a tap at " + LightAt());
            Assert.IsTrue(hit.transform.IsChildOf(target), where + ": a tap on " + LightAt() + " lands on " + Path(hit.transform));
            return hit;
        }

        void TapTheLight(string where) =>
            ExecuteEvents.Execute(CheckTheLightIsOnTop(where), new PointerEventData(null), ExecuteEvents.pointerClickHandler);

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

            if (!ClearOfTheSheet(pixelsW, pixelsH))
            {
                Assert.AreEqual("Sheet/Panel/Bar/Close", LightAt(), "the pad is under the sheet: first the way out of it");
                TapTheLight("step 6, sheet open");
                Settle();
                Assert.IsFalse(screen.SheetOpen);
            }
            Assert.AreEqual(OpenGround[Tutorial.PlaceRabbit], LightAt());
            TapTheLight("step 6, the pad in view");
            Settle();
            Assert.IsTrue(screen.Workers.IsOpen);
            Assert.AreEqual("WorkerPicker/Card/Scroll/Content/Rabbit " + Resting() + "/Put", LightAt());
            TapTheLight("step 6, choosing the rabbit");
            Settle();
            Assert.IsTrue(Tutorial.IsDone(runner.State), "the last tap on the light ends the guidance");
        }

        [TestCase(1080f, 1920f)]
        [TestCase(1080f, 2400f)]
        public void At_Every_Step_Taps_On_The_Light_Clear_Whatever_The_Player_Opened(float pixelsW, float pixelsH)
        {
            const string Detail = "RabbitSheet/Card/Close", Sheet = "Sheet/Panel/Bar/Close";
            Build("vi", false, pixelsW, pixelsH);
            var opened = new List<(string Name, int Tab, Action Open, string[] WaysOut)>();
            for (int tab = 0; tab < 4; tab++) opened.Add(("sheet " + tab, tab, () => { }, new string[0]));
            opened.Add(("rabbit detail", 3, () => screen.Detail.Open(runner.Defs, runner.State, runner.State.Rabbits[0].Id), new[] { Detail }));
            opened.Add(("item picker", 3, () =>
            {
                screen.Detail.Open(runner.Defs, runner.State, runner.State.Rabbits[0].Id);
                screen.Picker.Open(runner.State, runner.State.Rabbits[0].Id, ItemSlot.Hat);
            }, new[] { "Picker/Card/Close", Detail }));
            opened.Add(("upgrade all", 0, () => screen.UpgradeAll.Open(runner.Defs, runner.State), new[] { "UpgradeAll/Card/Close" }));
            opened.Add(("worker picker", -1, () => screen.Workers.Open(runner.Defs, runner.State, 0), new[] { "WorkerPicker/Card/Close" }));
            opened.Add(("station card", -1, () => screen.SelectStation(2), new string[0]));
            opened.Add(("arranging mode", -1, () => screen.EnterLayoutMode(), new[] { "LayoutBar/Done" }));

            for (int step = 0; step < Tutorial.Steps; step++)
                foreach ((string name, int tab, Action open, string[] waysOut) in opened)
                {
                    Learn(step);
                    if (tab >= 0) screen.OpenSheet(tab);
                    open();
                    Settle();
                    string where = "step " + (step + 1) + ", " + name, wanted = tab >= 0 && tab == OwnTab[step] ? InSheet[step] : OpenGround[step];
                    if (name == "station card") Assert.AreEqual(2, screen.Selected, where + ": the card is open");
                    var ways = new List<string>(waysOut);
                    if (tab >= 0 && wanted.StartsWith("Garden/")) ways.Add(Sheet);
                    foreach (string way in ways)
                    {
                        Assert.AreEqual(way, LightAt(), where);
                        TapTheLight(where);
                        Settle();
                    }
                    Assert.AreEqual(wanted, LightAt(), where);
                    CheckTheLightIsOnTop(where);
                }
        }

        [Test]
        public void The_Guide_Puts_Its_Light_Out_While_The_Station_Card_Covers_The_Target_And_Leaves_The_Card_Open()
        {
            Build("vi", false, 1080f, 1920f);
            foreach ((int step, int station) in new[] { (Tutorial.TapRabbit, 1), (Tutorial.RaiseTeapot, 1), (Tutorial.PlaceRabbit, 0) })
            {
                string where = "step " + (step + 1);
                Learn(step);
                screen.SelectStation(station);
                Settle();
                Assert.AreEqual(OpenGround[step], LightAt(), where + ": the card stands clear of the target");

                float down = CanvasRect((RectTransform)Frame.Find("Card")).center.y - Frame.InverseTransformPoint(Guide.Find("Hand").position).y;
                screen.SimulateGardenDrag(new Vector2(0f, down), false);
                Settle();
                Assert.AreEqual(station, screen.Selected, where + ": the card stays open while the garden is dragged");
                Assert.AreEqual("nothing", LightAt(), where);
                Assert.IsFalse(Guide.Find("Light").gameObject.activeSelf, where);
                Assert.IsTrue(Guide.Find("Plate").gameObject.activeInHierarchy, where + ": the step's words stay");

                screen.SimulateGardenDrag(new Vector2(0f, -down));
                Settle();
                Assert.AreEqual(station, screen.Selected, where + ": the card stays open when the garden is let go");
                Assert.AreEqual(OpenGround[step], LightAt(), where + ": the target is in view again");
            }
        }

        [Test]
        public void The_Guide_Puts_Its_Light_Out_When_The_Resting_Rabbit_Is_Scrolled_Out_Of_The_Picker()
        {
            Build("vi", false, 1080f, 1920f);
            Learn(Tutorial.PlaceRabbit);
            screen.Workers.Open(runner.Defs, runner.State, 1);
            Settle();
            string put = "WorkerPicker/Card/Scroll/Content/Rabbit " + Resting() + "/Put";
            Assert.AreEqual(put, LightAt());

            var content = (RectTransform)Frame.Find("WorkerPicker/Card/Scroll/Content");
            Vector2 home = content.anchoredPosition;
            content.anchoredPosition = home + new Vector2(0f, 900f);
            Step(OneFrame);
            Assert.AreEqual("nothing", LightAt());
            Assert.IsFalse(Guide.Find("Light").gameObject.activeSelf);

            content.anchoredPosition = home;
            Step(OneFrame);
            Assert.AreEqual(put, LightAt());
        }

        [Test]
        public void The_Guide_Puts_Its_Light_Out_Under_The_Rename_And_Away_Cards()
        {
            Build("vi", false, 1080f, 1920f);
            Learn(Tutorial.PlaceRabbit);
            screen.OpenSheet(3);
            screen.Detail.Open(runner.Defs, runner.State, Resting());
            screen.Rename.Open(runner.State, Resting());
            Settle();
            CheckLightOut("rename card");
            screen.Rename.Close();
            Settle();
            Assert.AreEqual("RabbitSheet/Card/Close", LightAt());

            Learn(Tutorial.PlaceRabbit);
            screen.Detail.Close();
            screen.AwayCard.Open(new AwayReport { Paid = new BigNum(50), Seconds = 3600 }, runner.State);
            Settle();
            CheckLightOut("away card");
            screen.AwayCard.Close();
            Settle();
            Assert.AreEqual(OpenGround[Tutorial.PlaceRabbit], LightAt());
        }

        void CheckLightOut(string where)
        {
            Assert.IsNull(screen.Guide.Target, where);
            Assert.IsFalse(Guide.Find("Light").gameObject.activeSelf, where);
            Assert.IsTrue(Guide.Find("Plate").gameObject.activeInHierarchy, where + ": the step's words stay");
        }

        [TestCase("Hat", "Picker/Card/Close")]
        [TestCase("Rename", "Rename/Card/Save")]
        public void A_Card_Opened_From_The_Rabbit_Card_Is_On_Top_Of_It(string button, string control)
        {
            Build("vi", false, 1080f, 1920f);
            screen.OpenSheet(3);
            screen.Detail.Open(runner.Defs, runner.State, runner.State.Rabbits[0].Id);
            Settle();
            Frame.Find("RabbitSheet/Card/Body/" + button).GetComponentInChildren<Button>().onClick.Invoke();
            Settle();
            var wanted = (RectTransform)Frame.Find(control);
            Assert.IsTrue(wanted.gameObject.activeInHierarchy, control);
            GameObject hit = GardenTop(CanvasRect(wanted).center, Frame);
            Assert.IsTrue(hit.transform.IsChildOf(wanted), "a tap on " + control + " lands on " + Path(hit.transform));
        }
    }
}
