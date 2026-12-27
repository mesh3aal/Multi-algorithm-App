using System;
using System.Security.Cryptography;
using System.Text;

namespace MultiAlgorithmApplication
{
    public partial class Form1 : Form
    {
        string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        char[] AlphaChArr = new[] { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k',
'l','m', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z' };

        char[] fullAlphabetChArr = new[] { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i','j', 'k', 'l',
'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z' };

        public Form1()
        {
            InitializeComponent();
        }

        private void Encrypt_Click(object sender, EventArgs e)
        {
            int KeyParseFromBox;
            bool numericable = Int32.TryParse(KeyTextBox.Text, out KeyParseFromBox);
            ChiperBox.Text = "";
            char[] PlainInputArray = PlainTextBox.Text.ToLower().ToArray();


            if (CaesarRD.Checked) //  ‘›Ì— ﬁÌ’— »«·„› «Õ
            {
                for (int i = 0; i < PlainInputArray.Length; i++)
                {
                    if (PlainInputArray[i] == ' ')
                    {
                        ChiperBox.Text += " ";
                        continue;
                    }
                    for (int j = 0; j < 26; j++)
                    {
                        if (PlainInputArray[i] == fullAlphabetChArr[j])
                        {
                            ChiperBox.Text += fullAlphabetChArr[(j + KeyParseFromBox) % 26];
                            break;
                        }
                    }
                }
            }
            else if (PlayfairRD.Checked) //  ‘›Ì— playfair
            {
                string key = KeyTextBox.Text.ToLower();
                //  »œÌ· ﬂ· Õ—› Ã«Ì »‹‹ «¯Ì
                string inputText = PlainTextBox.Text.ToLower().Replace("j", "i");
                // «” œ⁄«¡ «·œ«·… Ê Ê÷⁄ «·‰ ÌÃ… œ«Œ· «·”«Ì›—  Ìﬂ” 
                ChiperBox.Text = EncryptPlayfair(inputText, key);
            }
            else if (UnicodeRD.Checked) //  ‘›Ì— Unicode
            {
                ChiperBox.Clear();
                ChiperBox.Text += Convert.ToBase64String(Encoding.Unicode.GetBytes(PlainTextBox.Text));
            }
            else if (CaesarShift.Checked)
            {
                int shiftKey = KeyParseFromBox;
                foreach (char c in PlainTextBox.Text)
                {
                    if (char.IsLetter(c))
                    {
                        char offset = char.IsUpper(c) ? 'A' : 'a';
                        char shifted = (char)(((c - offset + shiftKey) % 26) + offset);
                        ChiperBox.Text += shifted;
                    }
                    else
                    {
                        ChiperBox.Text += c; // Leave non-letters as-is
                    }
                }
                PlainTextBox.Clear();
            }
            else if (Vigenere.Checked)
            {
                bool KeyAccept = true;
                string key = KeyTextBox.Text.ToUpper();
                for (int i = 0; i < key.Length; i++)
                {
                    if (!Alphabet.Contains(key[i]))
                    {
                        MessageBox.Show("Œÿ√ ›Ì «·„› «Õ ·«ÌÃ» «‰ ÌﬂÊ‰ ›—«€«  «Ê «Õ—› €Ì— «‰Ã·Ì“Ì…");
                        KeyAccept = false;
                        break;
                    }
                }

                if (KeyAccept)
                {
                    ChiperBox.Clear();
                    string plainText = PlainTextBox.Text;
                    string expandedKey = key;
                    while (expandedKey.Length < plainText.Length)
                    {
                        expandedKey += key;
                    }
                    expandedKey = expandedKey.Substring(0, plainText.Length);

                    int keyIndex = 0;

                    for (int j = 0; j < plainText.Length; j++)
                    {
                        if (Alphabet.Contains(char.ToUpper(plainText[j])))
                        {
                            char plainCharUpper = char.ToUpper(plainText[j]);
                            int plainIndex = Alphabet.IndexOf(plainCharUpper);
                            int keyCharIndex = Alphabet.IndexOf(expandedKey[j]);
                            int cipherIndex = mod(plainIndex + keyCharIndex, 26);
                            ChiperBox.Text += char.IsLower(plainText[j]) ? Alphabet[cipherIndex].ToString().ToLower() : Alphabet[cipherIndex];
                        }
                        else
                        {
                            ChiperBox.Text += plainText[j];

                        }
                    }
                }
                PlainTextBox.Clear();
            }
            else if (RSA_Alg.Checked)
            {
                plaintext = ByteConverter.GetBytes(PlainTextBox.Text);
                encryptedText = Encryption(plaintext, RSA.ExportParameters(false), false);
                ChiperBox.Text = ByteConverter.GetString(encryptedText);
            }
            PlainTextBox.Clear();
        }

        private void Decrypt_Click(object sender, EventArgs e)
        {
            int KeyParseFromBox;
            bool numericable = Int32.TryParse(KeyTextBox.Text, out KeyParseFromBox);
            if (CaesarRD.Checked) // ›ﬂ  ‘›Ì— ﬁÌ’—
            {
                PlainTextBox.Text = "";
                char[] ChipertextArray = ChiperBox.Text.ToLower().ToArray(); //  ÕÊÌ· «·‰’ «·„œŒ· ≈·Ï Õ—Ê› ’€Ì—…

                for (int i = 0; i < ChiperBox.Text.Length; i++)
                {
                    if (ChipertextArray[i] == ' ')
                    {
                        PlainTextBox.Text += " ";
                        continue;
                    }
                    for (int j = 0; j < 26; j++)
                    {
                        if (ChipertextArray[i] == fullAlphabetChArr[j])
                        {
                            int decryptedIndex = (j - KeyParseFromBox % 26 + 26) % 26;
                            PlainTextBox.Text += AlphaChArr[decryptedIndex];
                            break;
                        }
                    }
                }
            }
            else if (PlayfairRD.Checked)
            {
                string key = KeyTextBox.Text.ToLower();
                string ciphertext = ChiperBox.Text.ToLower().Replace("j", "i");
                PlainTextBox.Text = DecryptPlayfair(ciphertext, key);
            }
            else if (UnicodeRD.Checked)
            {
                PlainTextBox.Text = Encoding.Unicode.GetString(Convert.FromBase64String(ChiperBox.Text));
            }
            else if (CaesarShift.Checked)
            {
                int shift = KeyParseFromBox;

                PlainTextBox.Text = "";

                foreach (char c in ChiperBox.Text)
                {
                    if (char.IsLetter(c))
                    {
                        char offset = char.IsUpper(c) ? 'A' : 'a';

                        char decrypted = (char)(((c - offset - shift + 26) % 26) + offset);

                        PlainTextBox.Text += decrypted;
                    }
                    else
                    {
                        PlainTextBox.Text += c;
                    }
                }
                ChiperBox.Clear();
            }
            else if (Vigenere.Checked)
            {
                bool KeyAccept = true;
                PlainTextBox.Clear();

                string key = KeyTextBox.Text.ToUpper();
                string cipherText = ChiperBox.Text;
                for (int i = 0; i < key.Length; i++)
                {
                    if (!Alphabet.Contains(key[i]))
                    {
                        MessageBox.Show("Œÿ√ ›Ì «·„› «Õ ·«ÌÃ» «‰ ÌﬂÊ‰ ›—«€«  «Ê «Õ—› €Ì— «‰Ã·Ì“Ì…");
                        KeyAccept = false;
                        break;
                    }
                }

                if (KeyAccept)
                {
                    while (cipherText.Length > key.Length)
                        key += key;

                    int Index = 0;

                    for (int j = 0; j < ChiperBox.Text.Length; j++)
                    {
                        if (Alphabet.Contains(cipherText[j]))
                            PlainTextBox.Text += Alphabet[mod(Alphabet.IndexOf(char.ToUpper(cipherText[j])) - Alphabet.IndexOf(key[j - Index]) + 26, 26)];
                        else if (Alphabet.Contains(char.ToUpper(cipherText[j])))
                            PlainTextBox.Text += char.ToLower(Alphabet[mod(Alphabet.IndexOf(char.ToUpper(cipherText[j])) - Alphabet.IndexOf(key[j - Index]) + 26, 26)]);
                        else
                        {
                            PlainTextBox.Text += cipherText[j];
                            Index++;
                        }
                    }
                }
                ChiperBox.Clear();

            }
            else if (RSA_Alg.Checked)
            {
                byte[] decryptionTex = Decryption(encryptedText, RSA.ExportParameters(true), false);
                PlainTextBox.Text = ByteConverter.GetString(decryptionTex);
            }

            ChiperBox.Clear();
        }
        private string EncryptPlayfair(string text, string key)
        {
            // Ì „ ⁄„· „’›Ê›… 5◊5 »«” Œœ«„ œ«·… GeneratePlayFairMatrix
            // ÊÌﬂÊ‰ «·ÃœÊ· ÌÕ ÊÌ ⁄·Ï «·„› «Õ »«·≈÷«›… ≈·Ï «·‰’Ê’ «·›—Ìœ… ÊÌ „  Œ“Ì‰Â« ›Ì „ €Ì— „« —Ìﬂ”
            char[,] matrix = GeneratePlayfairMatrix(key);
            string ciphertext = "";

            // i+= 2 ·«‰ ›ÌÂ char1 Ê char2 ›·«“„   ŒÿÏ —ﬁ„Ì‰

            // «· ﬂ”   „ ≈—”«·… „⁄ «·œ«·… ﬂ»—«„Ì — «··Ì ÂÊ ‰’ «·»·«Ì‰  ﬂ” 
            for (int i = 0; i < text.Length; i += 2)
            {
                char char1 = text[i]; // «Ê· Õ—› ›Ì «··Ê»
                char char2 = (i + 1 < text.Length) ? text[i + 1] : 'x'; //«·Õ—› «·À«‰Ì ›Ì «·ﬂ·„… ≈–« ﬂ«‰ «·Õ—› «·Õ«·Ì + 1 «ﬁ· „‰ ÿÊ· «·ﬂ·„… ›ÌﬂÊ‰ Â–« «·„ €Ì— ÂÊ «·Õ—› «·À«‰Ì €Ì— ﬂ–« ÌﬂÊ‰ «ﬂ”

                // «–« ﬂ«‰ «·Õ—› «·«Ê· „ ÿ«»ﬁ ··Õ—› «·À«‰Ì Œ·Ì «·Õ—› «·À«‰Ì «ﬂ” Ê «—Ã⁄ »«·Ê» „ﬁœ«— Ê«Õœ
                if (char1 == char2)
                {
                    char2 = 'x';
                    i--;
                }
                // Ì „ Ê÷⁄ „Œ—Ã«  «·œ«·… ›Ì  ·ﬂ «·„ €Ì—«  ÊÂÌ  „À· „ﬂ«‰ «·Õ—› «·«Ê· Ê«·À«‰Ì ›Ì «·’› Ê «·⁄«„Êœ
                int row1, col1, row2, col2;
                FindCharInMatrix(matrix, char1, out row1, out col1);
                FindCharInMatrix(matrix, char2, out row2, out col2);

                if (row1 == row2) // ‰›” «·’›
                {
                    ciphertext += matrix[row1, (col1 + 1) % 5];
                    ciphertext += matrix[row2, (col2 + 1) % 5];
                }
                else if (col1 == col2) // ‰›” «·⁄„Êœ
                {
                    ciphertext += matrix[(row1 + 1) % 5, col1];
                    ciphertext += matrix[(row2 + 1) % 5, col2];
                }
                else // „” ÿÌ·
                {
                    ciphertext += matrix[row1, col2];
                    ciphertext += matrix[row2, col1];
                }
            }
            return ciphertext;
        }

        private string DecryptPlayfair(string text, string key)
        {
            // Ì „ ⁄„· „’›Ê›… 5◊5 »«” Œœ«„ œ«·… GeneratePlayFairMatrix
            // ÊÌﬂÊ‰ «·ÃœÊ· ÌÕ ÊÌ ⁄·Ï «·„› «Õ »«·≈÷«›… ≈·Ï «·‰’Ê’ «·›—Ìœ… ÊÌ „  Œ“Ì‰Â« ›Ì „ €Ì— „« —Ìﬂ”
            char[,] matrix = GeneratePlayfairMatrix(key);
            string plaintext = "";

            // «· ﬂ”   „ ≈—”«·… „⁄ «·œ«·… ﬂ»—«„Ì — «··Ì ÂÊ ‰’ «·»·«Ì‰  ﬂ” 
            for (int i = 0; i < text.Length; i += 2)
            {
                //  ÕœÌœ «·⁄‰’— «·«Ê·
                char char1 = text[i];
                //  ÕœÌœ «·⁄‰’— «·À«‰Ì
                char char2 = text[i + 1];

                int row1, col1, row2, col2;
                FindCharInMatrix(matrix, char1, out row1, out col1);
                FindCharInMatrix(matrix, char2, out row2, out col2);
                if (row1 == row2) // ‰›” «·’›
                {
                    // ≈–« ﬂ«‰ «·Õ—› «·«Ê· Ì«”ÊÌ «·À«‰Ì   „ ≈÷«›… ≈·Ï „ €Ì— «·»·«Ì‰  ﬂ”   «·Õ—› «·„ÊÃÊœ ›Ì «·⁄«„Êœ Ê «·’› «·„⁄ÿÏ
                    // «·ŒÊ«—“„Ì… «··Ì ÂÌ (col1/2 - 1 + 5) %5 
                    // «·‰«ﬁ’ 1 ⁄‘«‰ Ì»œ« «·«‰œﬂ” „‰ 0
                    // “«Ìœ 5 ⁄‘«‰ «·’›Ê› «·ﬂ·Ì… Ê «·«⁄„œ… «ﬁ’Ï ‘Ì Œ„”…
                    // »«ﬁÌ «·ﬁ”„… „‰ 5 ⁄‘«‰ Ì—Ã⁄ ··‰ﬁÿ… «·’›—Ì… «–« Ê’· «Ê  ŒÿÏ «·Œ„”…
                    plaintext += matrix[row1, (col1 - 1 + 5) % 5];
                    plaintext += matrix[row2, (col2 - 1 + 5) % 5];
                }
                else if (col1 == col2) // ‰›” «·⁄„Êœ
                {
                    // ·«‰Â« ⁄·Ï «·«⁄„œ… › ﬂÊ‰ «·«⁄„œ… À«» … Ê «·’›Ê›   Õ—ﬂ
                    plaintext += matrix[(row1 - 1 + 5) % 5, col1];
                    plaintext += matrix[(row2 - 1 + 5) % 5, col2];
                }
                else // „” ÿÌ·
                {
                    // €Ì— ﬂ–« «· ﬁ«ÿ⁄ ›Ì «·’› «·«Ê· Ê «·⁄«„Êœ «·À«‰Ì
                    plaintext += matrix[row1, col2];
                    plaintext += matrix[row2, col1];
                }
            }
            return plaintext;
        }

        private char[,] GeneratePlayfairMatrix(string key)
        {
            // ÌﬂÊı‰ „’›Ê›… ⁄·Ï »⁄œ 5◊5
            char[,] matrix = new char[5, 5];
            //Ì „ œ„Ã «·„› «Ã „⁄ ‰’ «·Õ—Ê› «·«»ÃœÌ… «·«‰Ã·Ì“Ì…
            string keyAlphabet = key + new string(AlphaChArr);
            // Ì „ Ê÷⁄ Â‰« «·‰’Ê’ «· Ì ·„   ﬂ—— ›Ì «·„› «Õ
            string uniqueKeyAlphabet = "";

            // ⁄„·Ì… «· ﬂ—«— ⁄·Ï KeyAlpahbet 
            foreach (char c in keyAlphabet)
            {
                // «–« ﬂ«‰ «·Õ—› ﬁœÂ „ÊÃÊœ ·«Ì „ Ê÷⁄Â ›Ì „ €Ì— «·Õ—Ê› «·›—Ìœ…
                if (!uniqueKeyAlphabet.Contains(c))
                {
                    uniqueKeyAlphabet += c;
                }
            }
            //  Ì” »œ· Õ—› «·‹ Ã«Ì »‹‹ ›—«€ ›Ì „ €Ì— «·Õ—Ê› «·›—Ìœ…
            uniqueKeyAlphabet = uniqueKeyAlphabet.Replace("j", "");

            int k = 0;
            //  ﬂ—«— «·’›Ê› 
            for (int i = 0; i < 5; i++)
            {
                //  ﬂ—«— «·«⁄„œ…
                for (int j = 0; j < 5; j++)
                {
                    matrix[i, j] = uniqueKeyAlphabet[k++];
                }
            }
            // Ì „ «—Ã«⁄ «·„’Ê›… »⁄œ  ⁄»∆ Â« »«·„› «Õ Ê «·Õ—Ê› «·›—Ìœ… „À·
            // «·„› «Õ : ajx

            // a ""x b c
            // d e f g h
            // k l m n o 
            // p q r s t 
            // u v w y z 

            return matrix;
        }


        // «ÌÃ«œ „Êﬁ⁄ «·Õ—› ⁄«„ÊœÌ« Ê «›ﬁÌ«
        private void FindCharInMatrix(char[,] matrix, char ch, out int row, out int col)
        {
            row = -1;
            col = -1;
            if (ch == 'j') ch = 'i'; //  ⁄«„· „⁄ 'j' ﬂ‹ 'i'
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    if (matrix[i, j] == ch)
                    {
                        // ÕÌ”ÊÌ ·Ê» Ê≈–« Ê’· «·⁄«„Êœ Ê «·’› ·‰›” «·Õ—› »ÌÕÿÂ„ ⁄·Ï „ €Ì— «·’› Ê «·⁄«„Êœ
                        row = i;
                        col = j;
                        return;
                    }
                }
            }
        }
        static public byte[] Encryption(byte[] Data, RSAParameters RSAKey, bool DoOAEPPadding)
        {
            try
            {
                byte[] encryptedData;
                using (RSACryptoServiceProvider RSA = new RSACryptoServiceProvider())
                {
                    RSA.ImportParameters(RSAKey);
                    encryptedData = RSA.Encrypt(Data, DoOAEPPadding);
                }
                return encryptedData;
            }
            catch (CryptographicException e)
            {
                MessageBox.Show(e.ToString());
                return null;
            }
        }

        static public byte[] Decryption(byte[] Data, RSAParameters RSAKey, bool DoOAEPPadding)
        {
            try
            {
                byte[] decryptedData;
                using (RSACryptoServiceProvider RSA = new RSACryptoServiceProvider())
                {
                    RSA.ImportParameters(RSAKey);
                    decryptedData = RSA.Decrypt(Data, DoOAEPPadding);
                }
                return decryptedData;
            }
            catch (CryptographicException e)
            {
                MessageBox.Show(e.ToString());
                return null;
            }
        }
        UnicodeEncoding ByteConverter = new UnicodeEncoding();
        RSACryptoServiceProvider RSA = new RSACryptoServiceProvider();
        byte[] plaintext;
        byte[] encryptedText;
        public static int mod(int a, int n)
        {
            return a - (int)Math.Floor((double)a / n) * n;
        }
        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (CaesarRD.Checked && Char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
            else if (PlayfairRD.Checked && Char.IsNumber(e.KeyChar))
            {
                e.Handled = true;
            }
            else if (Vigenere.Checked && Char.IsNumber(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            KeyTextBox.Clear();
            if (UnicodeRD.Checked)
            {
                KeyTextBox.Enabled = false;
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            label3.Text = "Key";
            KeyTextBox.Enabled = true;
            KeyTextBox.Clear();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            label3.Text = "Key";
            KeyTextBox.Enabled = true;
            KeyTextBox.Clear();
        }

        private void CaesarShift_CheckedChanged(object sender, EventArgs e)
        {
            label3.Text = "Shift Number";
            KeyTextBox.Enabled = true;
            KeyTextBox.Clear();
        }

        private void Vigenere_CheckedChanged(object sender, EventArgs e)
        {
            label3.Text = "Key";
            KeyTextBox.Enabled = true;
            KeyTextBox.Clear();
        }

        private void RSA_Alg_CheckedChanged(object sender, EventArgs e)
        {
            KeyTextBox.Enabled = false;
            KeyTextBox.Clear();
        }
    }
}