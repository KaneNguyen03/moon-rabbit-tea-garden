using UnityEngine;

namespace VuonTra.Game
{
    public sealed class StationBillboard : MonoBehaviour
    {
        [SerializeField] string id;
        [SerializeField] SpriteRenderer art;
        [SerializeField] StandLoop loop;

        public string Id => id;
        public SpriteRenderer Art => art;
        public StandLoop Loop => loop;

        public void Bind(string stationId, SpriteRenderer stationArt, StandLoop stationLoop)
        {
            id = stationId;
            art = stationArt;
            loop = stationLoop;
        }
    }
}
