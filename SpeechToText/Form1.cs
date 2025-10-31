using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Speech.Recognition;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SpeechToText
{
    public partial class Form1 : Form
    {
        private SpeechRecognitionEngine recognizer;
        private bool isListening = false;

        // UI element names are assumed to be: btnStartStop, txtResult, lblStatus

        public Form1()
        {
            InitializeComponent();
            // Initialize the speech recognition engine when the form loads
            InitializeSpeechRecognizer();
            this.Text = "C# Speech to Text"; // Set the window title
            btnStartStop.Text = "Start Listening";
        }

        private void InitializeSpeechRecognizer()
        {
            try
            {
                // Use "tr-TR" for Turkish or "en-US" for English recognition.
                // Requires the respective Windows language pack to be installed.
                recognizer = new SpeechRecognitionEngine(
                    new System.Globalization.CultureInfo("tr-TR")
                );

                // Set the default audio input device (microphone)
                recognizer.SetInputToDefaultAudioDevice();

                // Load a dictation grammar for free-form speech recognition
                recognizer.LoadGrammar(new DictationGrammar());

                // Assign event handlers
                recognizer.SpeechRecognized += Recognizer_SpeechRecognized;
                recognizer.SpeechHypothesized += Recognizer_SpeechHypothesized;

                lblStatus.Text = "Status: Recognition engine ready. (Language: tr-TR)";
            }
            catch (Exception ex)
            {
                // Notify if the engine fails to initialize
                MessageBox.Show("Speech recognition engine could not be initialized.\n" +
                                $"Error: {ex.Message}\n" +
                                "Ensure the required language pack (tr-TR) is installed.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Status: ERROR! (Engine failed to start)";
                btnStartStop.Enabled = false;
            }
        }

        // Triggered when speech is finalized and recognized (final result)
        private void Recognizer_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            if (e.Result != null && e.Result.Text != null)
            {
                string recognizedText = e.Result.Text;

                // It is useful to check the confidence level
                if (e.Result.Confidence >= 0.70)
                {
                    // Append the result to the TextBox (on a new line)
                    txtResult.AppendText($"{recognizedText}\r\n");
                    lblStatus.Text = $"Status: Speech recognized. Confidence: {e.Result.Confidence:P0}";
                }
                else
                {
                    // Update status if confidence is low
                    lblStatus.Text = $"Status: Low confidence speech detected. ({e.Result.Confidence:P0})";
                }
            }
        }

        // Triggered while speech is in progress (for temporary results)
        private void Recognizer_SpeechHypothesized(object sender, SpeechHypothesizedEventArgs e)
        {
            // Optional: You can display temporary results here if you wish.
            // Example: lblStatus.Text = $"Draft: {e.Result.Text}";
        }

        // Click event handler for the Start/Stop button
        private void btnStartStop_Click(object sender, EventArgs e)
        {
            if (isListening)
            {
                // Stop operation
                recognizer.RecognizeAsyncStop();
                btnStartStop.Text = "Start Listening";
                lblStatus.Text = "Status: Stopped.";
                isListening = false;
            }
            else
            {
                // Start operation
                txtResult.Text = ""; // Clear the TextBox before new listening session

                // Start listening in asynchronous and continuous recognition mode
                recognizer.RecognizeAsync(RecognizeMode.Multiple);

                btnStartStop.Text = "Stop Listening";
                lblStatus.Text = "Status: LISTENING... Please speak.";
                isListening = true;
            }
        }

        // Clean up the engine resources when the application closes
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (recognizer != null)
            {
                recognizer.RecognizeAsyncCancel(); // Cancel any ongoing recognition
                recognizer.Dispose(); // Release resources
            }
        }
    }
}
   