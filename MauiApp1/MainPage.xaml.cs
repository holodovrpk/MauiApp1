using System.Text.Json;

namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        async private void Button_Clicked(object sender, EventArgs e)
        {
            ResultLabel.Text = "";

            // 1) Читаем JSON из Resources/Raw/engineers.json


            var stream = await FileSystem.OpenAppPackageFileAsync("engineers.json");
            var reader = new StreamReader(stream);
            string json = await reader.ReadToEndAsync();

            // 2) Парсим список инженеров
            var engineers = JsonSerializer.Deserialize<List<Engineer>>(json);

            // 3) Проверяем логин/пароль
            string login = LoginEntry.Text;
            string pass = PasswordEntry.Text;

            var user = engineers.FirstOrDefault(x => x.login == login && x.password == pass);

            if (user == null)
            {
                ResultLabel.Text = "Неверный логин или пароль";
                return;
            }

            // 4) Успех
            ResultLabel.TextColor = Colors.Green;
            ResultLabel.Text = $"OK: {user.fullName} (id={user.id})";



            stream = await FileSystem.OpenAppPackageFileAsync("machines.json");
            reader = new StreamReader(stream);
            json = reader.ReadToEnd();

            ReqList.Machines = JsonSerializer.Deserialize<List<Machine>>(json);



            await Navigation.PushAsync(new CardPage());

            // Позже тут сделаем переход на страницу заявок
            // await Navigation.PushAsync(new RequestsPage(user.id));
        }
    }
}
