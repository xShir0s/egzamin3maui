namespace egzamin3
{
    public partial class MainPage : ContentPage
    {
        int clicks = 0;

        public MainPage()
        {
        
            InitializeComponent();
        }


        
        private void SliderValue(object sender, EventArgs e)
        {

            
            int wartosc = Convert.ToInt32(fontSlider.Value);
            fontSize.Text = $"Rozmiar:{wartosc}";
            fontSize.FontSize = wartosc;
        }


        private void LanguageChange(object sender, EventArgs e)
        {
           
            string[] Language = new string[3];
            Language[0] = "Dzień Dobry";
            Language[1] = "Buenos Dias";
            Language[2] = "Good Morning";
     
            clicks++;
            if (clicks == 1)
            {
                languageText.Text = Language[0];
               
            }
            if (clicks == 2)
            {
                languageText.Text = Language[1];
            }
            if (clicks == 3)
            {
                languageText.Text = Language[2];
            }
            if (clicks == 3)
            {
                clicks = 0;
            }

        }
    }
}
