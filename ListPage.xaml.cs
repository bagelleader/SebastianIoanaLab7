using SebastianIoanaLab7.Models;

namespace SebastianIoanaLab7;

public partial class ListPage : ContentPage
{
    public ListPage()
    {
        InitializeComponent();
    }

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        slist.Date = DateTime.UtcNow;
        Shop selectedShop = (ShopPicker.SelectedItem as Shop);
        slist.ShopID = selectedShop.ID;
        await App.Database.SaveShopListAsync(slist);
        await Navigation.PopAsync();
    }

    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        await App.Database.DeleteShopListAsync(slist);
        await Navigation.PopAsync();
    }

    async void OnChooseButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(
            new ProductPage((ShopList)this.BindingContext)
            {
                BindingContext = new Product()
            });
    }

    // Butonul din sarcina de laborator: Delete Item
    async void OnDeleteItemClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        var selected = listView.SelectedItem as Product;
        if (selected == null)
            return;

        // găsim legătura dintre lista curentă și produsul selectat
        var lp = await App.Database.GetListProductByIDsAsync(slist.ID, selected.ID);

        if (lp != null)
        {
            await App.Database.DeleteListProductAsync(lp);
        }

        // reîncărcăm produsele din lista curentă
        listView.ItemsSource = await App.Database.GetListProductsAsync(slist.ID);
    }

    // Pasul 15 – când intrăm pe pagină, încărcăm produsele din lista curentă
    protected override async void OnAppearing()
    {
        base.OnAppearing(); var items = await App.Database.GetShopsAsync();
        ShopPicker.ItemsSource = (System.Collections.IList)items;
        ShopPicker.ItemDisplayBinding = new Binding("ShopDetails");


        var shopl = (ShopList)BindingContext;
        listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
    }
}
