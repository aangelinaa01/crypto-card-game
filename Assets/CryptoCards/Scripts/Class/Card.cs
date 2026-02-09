using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.CryptoCards.Scripts.Class
{
    [System.Serializable]
    public class Card
    {
        public string character;
        public string background;
        public string backgroundColor;
        public string text;
        public string leftText;
        public string rightText;
        public int leftPropertyMoney;
        public int leftPropertyRating;
        public int leftPropertyHealth;
        public int leftPropertyInvestors;
        public int leftPropertyInside;
        public int rightPropertyMoney;
        public int rightPropertyRating;
        public int rightPropertyHealth;
        public int rightPropertyInvestors;
        public int rightPropertyInside;
        public float insiderPercent;
        public bool isDrop;
        public string type;
        public int bonusid;
        public int id;
        public int rightId;
        public int leftId;
        public int unlockLeftId;
        public int unlockRightId;
        public string loseText;
        public string winText;
        public int addCardPackId;
    }
}
