using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace MainForm.CS
{
    public partial class Assignment3 : Form // Card dealing application
    {
        private const int HAND_SIZE = 5;
        private const int NO_CARD = -1;

        private List<int> deck = new List<int>();
        private int[] hand = new int[HAND_SIZE];

        private PictureBox[] cardBoxes;
        private CheckBox[] keepBoxes;

        public Assignment3()
        {
            InitializeComponent();

            // PictureBoxes and CheckBoxes
            cardBoxes = new PictureBox[] { picCard1, picCard2, picCard3, picCard4, picCard5 };
            keepBoxes = new CheckBox[] { chkKeep1, chkKeep2, chkKeep3, chkKeep4, chkKeep5 };

            // Checkbox
            foreach (var pic in cardBoxes)
            {
                pic.Click += picCard_Click;
            }

            // Handle button 
            btnDeal.Click += btnDeal_Click;
            btnSave.Click += btnSave_Click;
            btnLoad.Click += btnLoad_Click;
        }

        private void Assignment3_Load(object sender, EventArgs e)
        {
            DealHand(); 
        }

        private void ShuffleDeck()
        {
            deck.Clear();
            for (int i = 0; i < imgCards.Images.Count; i++)
            {
                deck.Add(i);
            }

            Random rng = new Random();
            int n = deck.Count;
            while (n > 1)
            {
                n--;
                int k = rng.Next(n + 1);
                int temp = deck[k];
                deck[k] = deck[n];
                deck[n] = temp;
            }
        }

        private void DealHand() // Deal a new hand of cards
        {
            bool anyKept = keepBoxes.Any(cb => cb.Checked);

            if (!anyKept)
            {
                ShuffleDeck();
            }

            for (int i = 0; i < HAND_SIZE; i++)
            {
                if (!keepBoxes[i].Checked)
                {
                    if (deck.Count > 0)
                    {
                        hand[i] = deck[0];
                        deck.RemoveAt(0);
                    }
                    else
                    {
                        hand[i] = NO_CARD;
                    }
                }
            }

            UpdateHandDisplay();
        }

        private void UpdateHandDisplay() // Update the display of the hand
        {
            for (int i = 0; i < HAND_SIZE; i++)
            {
                if (hand[i] >= 0 && hand[i] < imgCards.Images.Count)
                {
                    cardBoxes[i].Image = imgCards.Images[hand[i]];
                }
                else
                {
                    cardBoxes[i].Image = null;
                }
            }
        }

        private void picCard_Click(object sender, EventArgs e) // Toggle keep checkbox when card is clicked
        {
            for (int i = 0; i < HAND_SIZE; i++)
            {
                if (sender == cardBoxes[i])
                {
                    keepBoxes[i].Checked = !keepBoxes[i].Checked;
                    break;
                }
            }
        }

        private void btnDeal_Click(object sender, EventArgs e)
        {
            DealHand();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDlg = new SaveFileDialog // Save the current hand to a file
            {
                InitialDirectory = @"C:\",
                DefaultExt = "txt",
                Filter = "Text files (*.txt)|*.txt"
            };

            if (saveDlg.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllLines(saveDlg.FileName, hand.Select(h => h.ToString()));
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDlg = new OpenFileDialog
            {
                InitialDirectory = @"C:\", // Directory to load a hand from a file
                DefaultExt = "txt",
                Filter = "Text files (*.txt)|*.txt" // Filter for text files
            };

            if (openDlg.ShowDialog() == DialogResult.OK)
            {
                string[] lines = File.ReadAllLines(openDlg.FileName); // Load a hand from a file

                for (int i = 0; i < HAND_SIZE; i++)
                {
                    if (i < lines.Length && int.TryParse(lines[i], out int cardIndex))
                    {
                        hand[i] = cardIndex;
                    }
                    else
                    {
                        hand[i] = NO_CARD;
                    }
                }

                UpdateHandDisplay();
            }
        }
    }
}
