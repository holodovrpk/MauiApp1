using System.Text.Json;

namespace MauiApp1;

public partial class CardPage : ContentPage
{
	public CardPage()
	{
		InitializeComponent();


        // Читаем machines.json из Resources/Raw


        loadFile();
       
    }

    async public Task loadFile()
    {
       

        // Собираем карточки заявок 
        var cards = ReqList.Machines.Select(m => new CardItem
        {
            Title = $"Заявка #{m.maintenance.requestId} • {m.maintenance.serviceType}",
            SubTitle = $"Статус: {m.maintenance.status} • Срок: {m.maintenance.dueDate} • Приоритет: {m.maintenance.priority}",
            Address = $"{m.address}  |  {m.model} ({m.serialNumber})"
        }).ToList();

        RequestsList.ItemsSource = cards;
    }

    private void Button_Clicked(object sender, EventArgs e)
    {

        if ((sender as Button).BindingContext is CardItem c)
        {
            DisplayAlert("Клик", c.Title, "OK");
        }
        
        
    }
}

// Простая модель карточки для отображения
public class CardItem
{
    public string Title { get; set; } = "";
    public string SubTitle { get; set; } = "";
    public string Address { get; set; } = "";
}


