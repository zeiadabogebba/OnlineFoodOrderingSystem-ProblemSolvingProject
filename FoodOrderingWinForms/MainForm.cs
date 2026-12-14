using System.Globalization;

namespace FoodOrderingWinForms;

// The whole frontend is this one window: a sidebar, a page header and five pages
// (sign in, menu, cart, orders, account) that swap in and out of the same area.
internal sealed class MainForm : Form
{
    private readonly FoodStore store;
    private Customer? current;

    // Shell
    private readonly Panel sidebar = new() { Dock = DockStyle.Left, BackColor = Ui.Sidebar };
    private readonly Panel main = new() { Dock = DockStyle.Fill, BackColor = Ui.Bg };
    private readonly Panel header = new() { Dock = DockStyle.Top, BackColor = Ui.Bg };
    private readonly Panel host = new() { Dock = DockStyle.Fill, BackColor = Ui.Bg };
    private readonly Toast toast = new();
    private Label pageTitle = null!, pageSubtitle = null!;
    private PillButton headerCart = null!;

    private NavButton navMenu = null!, navCart = null!, navOrders = null!, navAccount = null!;
    private Avatar userAvatar = null!;
    private Label userName = null!, userMeta = null!;
    private PillButton authButton = null!;

    // Pages
    private readonly Panel authPage = new() { Dock = DockStyle.Fill, BackColor = Ui.Bg, AutoScroll = true };
    private readonly Panel menuPage = new() { Dock = DockStyle.Fill, BackColor = Ui.Bg };
    private readonly Panel cartPage = new() { Dock = DockStyle.Fill, BackColor = Ui.Bg };
    private readonly Panel ordersPage = new() { Dock = DockStyle.Fill, BackColor = Ui.Bg };
    private readonly Panel accountPage = new() { Dock = DockStyle.Fill, BackColor = Ui.Bg, AutoScroll = true };
    private Panel? activePage;

    // Sign-in page
    private InputField loginId = null!;
    private Label loginError = null!;
    private InputField regName = null!, regEmail = null!, regPhone = null!, regAddress = null!;
    private Label regNameHint = null!, regEmailHint = null!, regPhoneHint = null!, regAddressHint = null!, regMessage = null!;

    // Menu page
    private readonly SmoothFlow categoryBar = new() { Dock = DockStyle.Top, WrapContents = false };
    private readonly SmoothFlow menuGrid = new() { Dock = DockStyle.Fill, AutoScroll = true };
    private readonly List<PillButton> categoryButtons = new();

    // Cart page
    private readonly SmoothFlow cartList = new() { Dock = DockStyle.Fill, AutoScroll = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };
    private Panel cartEmpty = null!;
    private Label subtotalValue = null!, taxValue = null!, deliveryValue = null!, totalValue = null!, checkoutError = null!;
    private InputField deliveryAddress = null!;
    private PillButton placeOrder = null!;

    // Orders page
    private readonly SmoothFlow orderList = new() { Dock = DockStyle.Fill, AutoScroll = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };
    private Panel ordersEmpty = null!;

    // Account page
    private Avatar accountAvatar = null!;
    private Label accountTitle = null!, accountSubtitle = null!;
    private InputField accName = null!, accEmail = null!, accPhone = null!, accAddress = null!;
    private Label accNameHint = null!, accEmailHint = null!, accPhoneHint = null!, accAddressHint = null!;

    private const string NameHint = "Letters and spaces only";
    private const string EmailHint = "Needs an @, a letter and a number";
    private const string PhoneHint = "Digits only";

    public MainForm()
    {
        store = new FoodStore(FoodStore.FindDataFolder());
        try
        {
            store.Load();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Couldn't read the saved data files:\n" + ex.Message, "Online Food Ordering",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        Text = "Online Food Ordering System";
        Font = Ui.Font(9.75f);
        BackColor = Ui.Bg;
        AutoScaleMode = AutoScaleMode.None;
        ClientSize = new Size(Ui.S(1260), Ui.S(800));
        MinimumSize = new Size(Ui.S(1140), Ui.S(740));
        StartPosition = FormStartPosition.CenterScreen;
        DoubleBuffered = true;
        KeyPreview = true;

        BuildSidebar();
        BuildMain();
        BuildAuthPage();
        BuildMenuPage();
        BuildCartPage();
        BuildOrdersPage();
        BuildAccountPage();

        Controls.Add(main);
        Controls.Add(sidebar);

        UpdateUserArea();
        UpdateCartBadge();
        ShowPage(menuPage);

        FormClosing += OnClosingSave;
    }

    // ------------------------------------------------------------------ shell

    private void BuildSidebar()
    {
        sidebar.Width = Ui.S(240);
        int inner = sidebar.Width - Ui.S(32);

        var logo = new RoundedPanel { Fill = Ui.Accent, BorderColor = Color.Empty, Radius = 12, Bounds = new Rectangle(Ui.S(20), Ui.S(28), Ui.S(46), Ui.S(46)) };
        var logoIcon = Ui.Text("🍽", Ui.Emoji(17f), Color.White, autoSize: false);
        logoIcon.Dock = DockStyle.Fill;
        logoIcon.TextAlign = ContentAlignment.MiddleCenter;
        logo.Controls.Add(logoIcon);

        var brand = Ui.Text("Food Ordering", Ui.Font(12.5f, semibold: true), Color.White);
        brand.Location = new Point(Ui.S(78), Ui.S(28));
        var tagline = Ui.Text("Select. Order. Enjoy.", Ui.Font(9f), Ui.SidebarMuted);
        tagline.Location = new Point(Ui.S(78), Ui.S(54));

        var section = Ui.Text("BROWSE", Ui.Font(8f, semibold: true), Ui.SidebarMuted);
        section.Location = new Point(Ui.S(22), Ui.S(110));

        navMenu = new NavButton("Menu", Ui.GlyphShop);
        navCart = new NavButton("Cart", Ui.GlyphCart);
        navOrders = new NavButton("My orders", Ui.GlyphOrders);
        navAccount = new NavButton("Account", Ui.GlyphPerson);
        int y = Ui.S(134);
        foreach (var nav in new[] { navMenu, navCart, navOrders, navAccount })
        {
            nav.SetBounds(Ui.S(16), y, inner, Ui.S(46));
            y += Ui.S(52);
            sidebar.Controls.Add(nav);
        }
        navMenu.Click += (_, _) => ShowPage(menuPage);
        navCart.Click += (_, _) => RequireLogin(() => ShowPage(cartPage));
        navOrders.Click += (_, _) => RequireLogin(() => ShowPage(ordersPage));
        navAccount.Click += (_, _) => RequireLogin(() => ShowPage(accountPage));

        // Signed-in user at the bottom
        var userArea = new Panel { Dock = DockStyle.Bottom, Height = Ui.S(150), BackColor = Ui.Sidebar };
        var userCard = new RoundedPanel { Fill = Ui.SidebarHover, BorderColor = Color.Empty, Radius = 12, Bounds = new Rectangle(Ui.S(16), 0, inner, Ui.S(70)) };
        userAvatar = new Avatar { Bounds = new Rectangle(Ui.S(14), Ui.S(16), Ui.S(38), Ui.S(38)) };
        userName = Ui.Text("", Ui.Font(10f, semibold: true), Color.White, autoSize: false);
        userName.SetBounds(Ui.S(62), Ui.S(14), inner - Ui.S(72), Ui.S(22));
        userName.AutoEllipsis = true;
        userMeta = Ui.Text("", Ui.Font(8.75f), Ui.SidebarMuted, autoSize: false);
        userMeta.SetBounds(Ui.S(62), Ui.S(36), inner - Ui.S(72), Ui.S(20));
        userCard.Controls.AddRange(new Control[] { userAvatar, userName, userMeta });

        authButton = new PillButton { Bounds = new Rectangle(Ui.S(16), Ui.S(82), inner, Ui.S(42)) };
        authButton.Click += (_, _) =>
        {
            if (current == null) ShowPage(authPage);
            else LogOut();
        };
        userArea.Controls.Add(userCard);
        userArea.Controls.Add(authButton);

        sidebar.Controls.AddRange(new Control[] { logo, brand, tagline, section, userArea });
    }

    private void BuildMain()
    {
        main.Padding = new Padding(Ui.S(32), Ui.S(26), Ui.S(32), Ui.S(8));
        header.Height = Ui.S(88);

        pageTitle = Ui.Text("", Ui.Font(20f, semibold: true), Ui.Ink);
        pageTitle.Location = new Point(0, 0);
        pageSubtitle = Ui.Text("", Ui.Font(10.5f), Ui.Muted);
        pageSubtitle.Location = new Point(Ui.S(2), Ui.S(44));

        headerCart = new PillButton
        {
            Glyph = Ui.GlyphCart,
            Fill = Ui.Card,
            HoverFill = Ui.AccentSoft,
            TextColor = Ui.Ink,
            BorderColor = Ui.Line,
            Size = new Size(Ui.S(200), Ui.S(44)),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
        };
        headerCart.Click += (_, _) => RequireLogin(() => ShowPage(cartPage));
        header.Controls.AddRange(new Control[] { pageTitle, pageSubtitle, headerCart });
        header.Resize += (_, _) => headerCart.Location = new Point(header.Width - headerCart.Width, Ui.S(2));

        foreach (var page in new[] { authPage, menuPage, cartPage, ordersPage, accountPage })
        {
            page.Visible = false;
            host.Controls.Add(page);
        }

        main.Controls.Add(host);
        main.Controls.Add(header);
        main.Controls.Add(toast);
        main.Resize += (_, _) => toast.Reposition();
    }

    private void ShowPage(Panel page)
    {
        if (page == cartPage) RefreshCart();
        else if (page == ordersPage) RefreshOrders();
        else if (page == accountPage) LoadAccount();
        else if (page == authPage) ResetAuthErrors();

        activePage = page;
        foreach (Control c in host.Controls) c.Visible = c == page;
        navMenu.Active = page == menuPage;
        navCart.Active = page == cartPage;
        navOrders.Active = page == ordersPage;
        navAccount.Active = page == accountPage;
        headerCart.Visible = page == menuPage && current != null;
        UpdateHeader();
    }

    private void UpdateHeader()
    {
        (pageTitle.Text, pageSubtitle.Text) = activePage switch
        {
            _ when activePage == menuPage => (current == null ? "Menu" : $"Hungry, {FirstName(current.Name)}?",
                "Welcome. Select. Order. Enjoy."),
            _ when activePage == cartPage => ("Your cart", CartSummaryLine()),
            _ when activePage == ordersPage => ("My orders", "Track your current order and look back at past ones"),
            _ when activePage == accountPage => ("Account", "View and update your details"),
            _ => ("Log in or sign up", "Use your customer ID to log in, or create an account in a few seconds"),
        };
    }

    private string CartSummaryLine()
    {
        int count = store.Cart.Sum(l => l.Quantity);
        return count == 0
            ? "Nothing here yet"
            : $"{count} {(count == 1 ? "item" : "items")} · 12% tax and a {Ui.Money(FoodStore.DeliveryCharge)} delivery charge are added at checkout";
    }

    private void RequireLogin(Action action)
    {
        if (current == null)
        {
            ShowPage(authPage);
            toast.Show("Please log in first.", error: true);
            return;
        }
        action();
    }

    private void UpdateUserArea()
    {
        if (current == null)
        {
            userAvatar.Text = "?";
            userAvatar.Fill = Ui.SidebarActive;
            userName.Text = "Guest";
            userMeta.Text = "Not logged in";
            authButton.Text = "Log in or sign up";
            authButton.Glyph = Ui.GlyphPerson;
            authButton.Fill = Ui.Accent;
            authButton.HoverFill = Ui.AccentDark;
        }
        else
        {
            userAvatar.Text = Initial(current.Name);
            userAvatar.Fill = Ui.Accent;
            userName.Text = current.Name;
            userMeta.Text = $"Customer ID {current.Id}";
            authButton.Text = "Log out";
            authButton.Glyph = Ui.GlyphSignOut;
            authButton.Fill = Ui.SidebarHover;
            authButton.HoverFill = Ui.SidebarActive;
        }
        authButton.Invalidate();
        userAvatar.Invalidate();
        headerCart.Visible = activePage == menuPage && current != null;
    }

    private void UpdateCartBadge()
    {
        int count = store.Cart.Sum(l => l.Quantity);
        navCart.Badge = count;
        headerCart.Text = count == 0 ? "Cart is empty" : $"View cart · {Ui.Money(store.Total)}";
    }

    private void OnClosingSave(object? sender, FormClosingEventArgs e)
    {
        try
        {
            store.SaveAndExit();
        }
        catch (Exception ex)
        {
            var answer = MessageBox.Show("Couldn't save your data:\n" + ex.Message + "\n\nClose anyway?",
                "Online Food Ordering", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer == DialogResult.No) e.Cancel = true;
        }
    }

    // ------------------------------------------------------------------ sign in / sign up

    private void BuildAuthPage()
    {
        int loginW = Ui.S(330), regW = Ui.S(500), gap = Ui.S(24), cardH = Ui.S(430);
        var row = new Panel { Size = new Size(loginW + gap + regW, cardH + Ui.S(8)), BackColor = Ui.Bg };

        // Log in
        var login = new RoundedPanel { Bounds = new Rectangle(0, 0, loginW, cardH) };
        int pad = Ui.S(28), w = loginW - pad * 2;
        var wave = new RoundedPanel { Fill = Ui.AccentSoft, BorderColor = Color.Empty, Radius = 14, Bounds = new Rectangle(pad, pad, Ui.S(54), Ui.S(54)) };
        var waveIcon = Ui.Text("👋", Ui.Emoji(18f), Ui.Accent, autoSize: false);
        waveIcon.Dock = DockStyle.Fill;
        waveIcon.TextAlign = ContentAlignment.MiddleCenter;
        wave.Controls.Add(waveIcon);

        var loginTitle = Ui.Text("Welcome back", Ui.Font(15f, semibold: true), Ui.Ink);
        loginTitle.Location = new Point(pad, Ui.S(98));
        var loginSub = Ui.Text("Log in with the customer ID you got when you signed up.", Ui.Font(9.75f), Ui.Muted, autoSize: false);
        loginSub.SetBounds(pad, Ui.S(132), w, Ui.S(44));

        var idLabel = Ui.Text("Customer ID", Ui.Font(9.25f, semibold: true), Ui.Ink);
        idLabel.Location = new Point(pad, Ui.S(192));
        loginId = new InputField("e.g. 1") { Bounds = new Rectangle(pad, Ui.S(216), w, Ui.S(42)) };
        loginId.Box.KeyPress += (_, e) => { if (!char.IsControl(e.KeyChar) && !char.IsAsciiDigit(e.KeyChar)) e.Handled = true; };
        loginId.Box.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Login(); } };
        loginError = Ui.Text("", Ui.Font(9f), Ui.Red, autoSize: false);
        loginError.SetBounds(pad, Ui.S(262), w, Ui.S(22));

        var loginButton = new PillButton { Text = "Log in", Bounds = new Rectangle(pad, Ui.S(290), w, Ui.S(46)) };
        loginButton.Click += (_, _) => Login();

        login.Controls.AddRange(new Control[] { wave, loginTitle, loginSub, idLabel, loginId, loginError, loginButton });

        // Create account
        var register = new RoundedPanel { Bounds = new Rectangle(loginW + gap, 0, regW, cardH) };
        int col = (regW - pad * 2 - Ui.S(20)) / 2;
        var regTitle = Ui.Text("New here? Create an account", Ui.Font(15f, semibold: true), Ui.Ink);
        regTitle.Location = new Point(pad, pad);
        var regSub = Ui.Text("You'll get a customer ID to log in with next time.", Ui.Font(9.75f), Ui.Muted);
        regSub.Location = new Point(pad, Ui.S(62));

        (regName, regNameHint) = AddField(register, "Full name", "e.g. Mohab Ibrahim", NameHint, pad, Ui.S(104), col);
        (regEmail, regEmailHint) = AddField(register, "Email", "e.g. mohab1@example.com", EmailHint, pad + col + Ui.S(20), Ui.S(104), col);
        (regPhone, regPhoneHint) = AddField(register, "Phone", "e.g. 01012345678", PhoneHint, pad, Ui.S(214), col);
        (regAddress, regAddressHint) = AddField(register, "Address", "Street, building, floor", "Where we deliver by default", pad + col + Ui.S(20), Ui.S(214), col);
        regPhone.Box.KeyPress += (_, e) => { if (!char.IsControl(e.KeyChar) && !char.IsAsciiDigit(e.KeyChar)) e.Handled = true; };

        var regButton = new PillButton { Text = "Create account", Bounds = new Rectangle(pad, Ui.S(324), regW - pad * 2, Ui.S(46)) };
        regButton.Click += (_, _) => Register();
        regMessage = Ui.Text("", Ui.Font(9f), Ui.Red, autoSize: false);
        regMessage.SetBounds(pad, Ui.S(378), regW - pad * 2, Ui.S(22));

        register.Controls.AddRange(new Control[] { regTitle, regSub, regButton, regMessage });

        row.Controls.Add(login);
        row.Controls.Add(register);
        authPage.Controls.Add(row);
        authPage.Resize += (_, _) => row.Location = new Point(Math.Max(0, (authPage.ClientSize.Width - row.Width) / 2), Ui.S(4));
    }

    private (InputField Field, Label Hint) AddField(Control parent, string label, string placeholder, string hint, int x, int y, int width)
    {
        var caption = Ui.Text(label, Ui.Font(9.25f, semibold: true), Ui.Ink);
        caption.Location = new Point(x, y);
        var field = new InputField(placeholder) { Bounds = new Rectangle(x, y + Ui.S(24), width, Ui.S(42)) };
        var hintLabel = Ui.Text(hint, Ui.Font(8.75f), Ui.Muted, autoSize: false);
        hintLabel.SetBounds(x, y + Ui.S(70), width, Ui.S(36));
        hintLabel.Tag = hint;
        parent.Controls.AddRange(new Control[] { caption, field, hintLabel });
        return (field, hintLabel);
    }

    // Shows the rule as a hint, or the error in red when the value breaks it.
    private static bool Check(InputField field, Label hint, bool ok, string error)
    {
        field.Error = !ok;
        hint.Text = ok ? (string)hint.Tag! : error;
        hint.ForeColor = ok ? Ui.Muted : Ui.Red;
        return ok;
    }

    private void ResetAuthErrors()
    {
        loginError.Text = "";
        loginId.Error = false;
        regMessage.Text = "";
        foreach (var (f, h) in new[] { (regName, regNameHint), (regEmail, regEmailHint), (regPhone, regPhoneHint), (regAddress, regAddressHint) })
            Check(f, h, true, "");
    }

    private void Login()
    {
        if (!int.TryParse(loginId.Value.Trim(), out int id))
        {
            loginId.Error = true;
            loginError.Text = "Enter your customer ID (numbers only).";
            return;
        }
        var customer = store.Find(id);
        if (customer == null)
        {
            loginId.Error = true;
            loginError.Text = "Invalid Customer ID. Please try again.";
            return;
        }
        loginId.Value = "";
        SignIn(customer);
        toast.Show($"Login successful! Welcome back, {FirstName(customer.Name)}.");
    }

    private void Register()
    {
        string name = regName.Value.Trim(), email = regEmail.Value.Trim(), phone = regPhone.Value.Trim(), address = regAddress.Value.Trim();
        bool ok = Check(regName, regNameHint, FoodStore.IsValidName(name), "Invalid name! Use only letters and spaces.");
        ok &= Check(regEmail, regEmailHint, FoodStore.IsValidEmail(email), "Invalid email! It needs an @, letters and numbers.");
        ok &= Check(regPhone, regPhoneHint, FoodStore.IsValidPhone(phone), "Invalid phone! Use digits only.");
        ok &= Check(regAddress, regAddressHint, address.Length > 0, "Enter an address for deliveries.");
        if (!ok) return;

        try
        {
            var customer = store.Register(name, email, phone, address);
            foreach (var f in new[] { regName, regEmail, regPhone, regAddress }) f.Value = "";
            SignIn(customer);
            toast.Show($"Registration successful! Your customer ID is {customer.Id}. Keep it to log in next time.", milliseconds: 6500);
        }
        catch (Exception ex)
        {
            regMessage.Text = ex.Message;
        }
    }

    private void SignIn(Customer customer)
    {
        current = customer;
        store.Cart.Clear();
        deliveryAddress.Value = customer.Address;
        UpdateUserArea();
        UpdateCartBadge();
        ShowPage(menuPage);
    }

    private void LogOut()
    {
        current = null;
        store.Cart.Clear();
        deliveryAddress.Value = "";
        UpdateUserArea();
        UpdateCartBadge();
        ShowPage(menuPage);
        toast.Show("You're logged out.");
    }

    // ------------------------------------------------------------------ menu

    private void BuildMenuPage()
    {
        categoryBar.Height = Ui.S(56);
        categoryBar.Padding = new Padding(0, 0, 0, Ui.S(12));
        foreach (var category in new[] { "All" }.Concat(FoodStore.Categories))
        {
            var button = new PillButton
            {
                Text = category,
                Tag = category,
                Radius = 20,
                Height = Ui.S(40),
                Margin = new Padding(0, 0, Ui.S(10), 0),
            };
            button.Width = TextRenderer.MeasureText(category, button.Font).Width + Ui.S(40);
            button.Click += (_, _) => SelectCategory(category);
            categoryButtons.Add(button);
            categoryBar.Controls.Add(button);
        }

        menuGrid.Padding = new Padding(0, 0, 0, Ui.S(16));
        foreach (var item in store.Menu) menuGrid.Controls.Add(MakeMenuCard(item));
        menuGrid.Resize += (_, _) => FitMenuCards();

        menuPage.Controls.Add(menuGrid);
        menuPage.Controls.Add(categoryBar);
        SelectCategory("All");
    }

    // Stretch the cards so each row fills the width instead of leaving a gap on the right.
    private void FitMenuCards()
    {
        int gap = Ui.S(18), min = Ui.S(232);
        // Leave room for the vertical scrollbar even when it's hidden, so filtering never adds a horizontal one.
        int available = menuGrid.Width - SystemInformation.VerticalScrollBarWidth - Ui.S(4);
        if (available <= min) return;
        // FlowLayoutPanel counts every card's right margin, the last one in a row included.
        int columns = Math.Max(1, available / (min + gap));
        int width = available / columns - gap;
        menuGrid.SuspendLayout();
        foreach (Control card in menuGrid.Controls) card.Width = width;
        menuGrid.ResumeLayout();
    }

    private void SelectCategory(string category)
    {
        foreach (var b in categoryButtons)
        {
            bool on = (string)b.Tag! == category;
            b.Fill = on ? Ui.Ink : Ui.Card;
            b.HoverFill = on ? Ui.Ink : Ui.AccentSoft;
            b.TextColor = on ? Color.White : Ui.Ink;
            b.BorderColor = on ? Color.Empty : Ui.Line;
            b.Invalidate();
        }
        menuGrid.SuspendLayout();
        foreach (Control card in menuGrid.Controls)
            card.Visible = category == "All" || ((MenuItem)card.Tag!).Category == category;
        menuGrid.ResumeLayout();
        menuGrid.AutoScrollPosition = Point.Empty;
    }

    private Control MakeMenuCard(MenuItem item)
    {
        var (fg, soft) = Ui.CategoryColors(item.Category);
        var card = new RoundedPanel
        {
            Size = new Size(Ui.S(240), Ui.S(222)),
            Margin = new Padding(0, 0, Ui.S(18), Ui.S(18)),
            Tag = item,
        };
        int pad = Ui.S(18);

        var tile = new RoundedPanel { Fill = soft, BorderColor = Color.Empty, Radius = 14, Bounds = new Rectangle(pad, pad, Ui.S(60), Ui.S(60)) };
        var icon = Ui.Text(item.Icon, Ui.Emoji(20f), fg, autoSize: false);
        icon.Dock = DockStyle.Fill;
        icon.TextAlign = ContentAlignment.MiddleCenter;
        tile.Controls.Add(icon);

        var price = Ui.Text(Ui.Money(item.Price), Ui.Font(10.5f, semibold: true), Ui.Ink, autoSize: false);
        price.TextAlign = ContentAlignment.MiddleRight;
        price.SetBounds(card.Width - pad - Ui.S(120), pad, Ui.S(120), Ui.S(24));
        price.Anchor = AnchorStyles.Top | AnchorStyles.Right;

        var category = Ui.Text(item.Category.ToUpperInvariant(), Ui.Font(8f, semibold: true), fg);
        category.Location = new Point(pad, Ui.S(92));
        var name = Ui.Text(item.Name, Ui.Font(12.5f, semibold: true), Ui.Ink, autoSize: false);
        name.SetBounds(pad, Ui.S(112), card.Width - pad * 2, Ui.S(30));
        name.AutoEllipsis = true;
        name.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        var stepper = new QtyStepper { Location = new Point(pad, Ui.S(166)), Maximum = 20 };
        var add = new PillButton
        {
            Text = "Add",
            Glyph = Ui.GlyphCart,
            Bounds = new Rectangle(card.Width - pad - Ui.S(104), Ui.S(166), Ui.S(104), Ui.S(36)),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
        };
        add.Click += (_, _) => AddToCart(item, stepper);

        card.Controls.AddRange(new Control[] { tile, price, category, name, stepper, add });
        return card;
    }

    private void AddToCart(MenuItem item, QtyStepper stepper)
    {
        if (current == null)
        {
            ShowPage(authPage);
            toast.Show("Log in or create an account to start your order.", error: true);
            return;
        }
        int quantity = stepper.Value;
        var error = store.AddToCart(item, quantity);
        if (error != null)
        {
            toast.Show(error, error: true);
            return;
        }
        stepper.Value = 1;
        UpdateCartBadge();
        toast.Show($"{item.Name} ×{quantity} added to cart");
    }

    // ------------------------------------------------------------------ cart

    private void BuildCartPage()
    {
        var right = new Panel { Dock = DockStyle.Right, Width = Ui.S(350), BackColor = Ui.Bg };
        var spacer = new Panel { Dock = DockStyle.Right, Width = Ui.S(24), BackColor = Ui.Bg };

        var summary = new RoundedPanel { Bounds = new Rectangle(0, 0, right.Width, Ui.S(448)), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
        int pad = Ui.S(24), w = right.Width - pad * 2;
        var title = Ui.Text("Order summary", Ui.Font(13f, semibold: true), Ui.Ink);
        title.Location = new Point(pad, Ui.S(22));
        subtotalValue = SummaryRow(summary, "Subtotal", Ui.S(68), pad, w);
        taxValue = SummaryRow(summary, "Tax (12%)", Ui.S(100), pad, w);
        deliveryValue = SummaryRow(summary, "Delivery", Ui.S(132), pad, w);
        var divider = Ui.Divider();
        divider.SetBounds(pad, Ui.S(170), w, 1);

        var totalLabel = Ui.Text("Total", Ui.Font(12f, semibold: true), Ui.Ink);
        totalLabel.Location = new Point(pad, Ui.S(188));
        totalValue = Ui.Text("", Ui.Font(16f, semibold: true), Ui.Accent, autoSize: false);
        totalValue.TextAlign = ContentAlignment.MiddleRight;
        totalValue.SetBounds(pad, Ui.S(180), w, Ui.S(36));

        var deliverTo = Ui.Text("Deliver to", Ui.Font(9.25f, semibold: true), Ui.Ink);
        deliverTo.Location = new Point(pad, Ui.S(240));
        deliveryAddress = new InputField("Street, building, floor") { Bounds = new Rectangle(pad, Ui.S(264), w, Ui.S(42)) };
        deliveryAddress.Box.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; PlaceOrder(); } };
        checkoutError = Ui.Text("", Ui.Font(9f), Ui.Red, autoSize: false);
        checkoutError.SetBounds(pad, Ui.S(310), w, Ui.S(22));

        placeOrder = new PillButton { Text = "Place order", Bounds = new Rectangle(pad, Ui.S(338), w, Ui.S(50)), Font = Ui.Font(11f, semibold: true) };
        placeOrder.Click += (_, _) => PlaceOrder();
        var note = Ui.Text("Your previous order is marked delivered when you place a new one.", Ui.Font(8.5f), Ui.Muted, autoSize: false);
        note.SetBounds(pad, Ui.S(396), w, Ui.S(36));

        summary.Controls.AddRange(new Control[] { title, divider, totalLabel, totalValue, deliverTo, deliveryAddress, checkoutError, placeOrder, note });
        right.Controls.Add(summary);

        cartEmpty = MakeEmptyState("🛒", "Your cart is empty", "Pick something from the menu and it will show up here.", "Browse the menu", () => ShowPage(menuPage));
        cartList.Resize += (_, _) => FitRows(cartList);

        cartPage.Controls.Add(cartList);
        cartPage.Controls.Add(cartEmpty);
        cartPage.Controls.Add(spacer);
        cartPage.Controls.Add(right);
    }

    private static Label SummaryRow(Control parent, string label, int y, int x, int width)
    {
        var name = Ui.Text(label, Ui.Font(10f), Ui.Muted);
        name.Location = new Point(x, y);
        var value = Ui.Text("", Ui.Font(10f, semibold: true), Ui.Ink, autoSize: false);
        value.TextAlign = ContentAlignment.TopRight;
        value.SetBounds(x, y, width, Ui.S(22));
        parent.Controls.Add(name);
        parent.Controls.Add(value);
        return value;
    }

    private void RefreshCart()
    {
        ClearChildren(cartList);
        cartList.SuspendLayout();
        foreach (var line in store.Cart) cartList.Controls.Add(MakeCartRow(line));
        cartList.ResumeLayout();
        FitRows(cartList);

        bool empty = store.Cart.Count == 0;
        cartList.Visible = !empty;
        cartEmpty.Visible = empty;
        checkoutError.Text = "";
        deliveryAddress.Error = false;
        if (current != null && string.IsNullOrWhiteSpace(deliveryAddress.Value)) deliveryAddress.Value = current.Address;
        UpdateSummary();
    }

    private void UpdateSummary()
    {
        bool empty = store.Cart.Count == 0;
        subtotalValue.Text = Ui.Money(store.Subtotal);
        taxValue.Text = Ui.Money(store.Tax);
        deliveryValue.Text = empty ? Ui.Money(0) : Ui.Money(FoodStore.DeliveryCharge);
        totalValue.Text = empty ? Ui.Money(0) : Ui.Money(store.Total);
        placeOrder.Enabled = !empty;
        placeOrder.Text = empty ? "Place order" : $"Place order · {Ui.Money(store.Total)}";
        UpdateCartBadge();
        if (activePage == cartPage) UpdateHeader();
    }

    private Control MakeCartRow(OrderLine line)
    {
        var item = store.Menu.FirstOrDefault(m => m.Id == line.ItemId);
        var (fg, soft) = Ui.CategoryColors(item?.Category ?? "");
        var row = new RoundedPanel
        {
            Width = Math.Max(Ui.S(400), cartList.ClientSize.Width - Ui.S(2)),
            Height = Ui.S(86),
            Margin = new Padding(0, 0, 0, Ui.S(12)),
        };
        int pad = Ui.S(16);

        var tile = new RoundedPanel { Fill = soft, BorderColor = Color.Empty, Radius = 12, Bounds = new Rectangle(pad, Ui.S(15), Ui.S(56), Ui.S(56)) };
        var icon = Ui.Text(item?.Icon ?? "🍽", Ui.Emoji(17f), fg, autoSize: false);
        icon.Dock = DockStyle.Fill;
        icon.TextAlign = ContentAlignment.MiddleCenter;
        tile.Controls.Add(icon);

        var name = Ui.Text(line.Name, Ui.Font(11.5f, semibold: true), Ui.Ink);
        name.Location = new Point(Ui.S(88), Ui.S(18));
        var each = Ui.Text($"{Ui.Money(line.Price)} each", Ui.Font(9.5f), Ui.Muted);
        each.Location = new Point(Ui.S(88), Ui.S(46));

        var remove = new PillButton
        {
            Glyph = Ui.GlyphDelete,
            AccessibleName = $"Remove {line.Name}",
            Fill = Ui.Card,
            HoverFill = Ui.RedSoft,
            TextColor = Ui.Muted,
            Radius = 10,
            Bounds = new Rectangle(row.Width - pad - Ui.S(40), Ui.S(23), Ui.S(40), Ui.S(40)),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
        };
        var lineTotal = Ui.Text(Ui.Money(line.LineTotal), Ui.Font(11.5f, semibold: true), Ui.Ink, autoSize: false);
        lineTotal.TextAlign = ContentAlignment.MiddleRight;
        lineTotal.SetBounds(remove.Left - Ui.S(14) - Ui.S(130), Ui.S(25), Ui.S(130), Ui.S(36));
        lineTotal.Anchor = AnchorStyles.Top | AnchorStyles.Right;

        var stepper = new QtyStepper { Maximum = 99 };
        stepper.Location = new Point(lineTotal.Left - Ui.S(20) - stepper.Width, Ui.S(25));
        stepper.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        stepper.Value = line.Quantity;
        stepper.ValueChanged += (_, _) =>
        {
            line.Quantity = stepper.Value;
            lineTotal.Text = Ui.Money(line.LineTotal);
            UpdateSummary();
        };

        remove.Click += (_, _) =>
        {
            store.Cart.Remove(line);
            RefreshCart();
            toast.Show($"{line.Name} removed from cart");
        };

        row.Controls.AddRange(new Control[] { tile, name, each, stepper, lineTotal, remove });
        return row;
    }

    private void PlaceOrder()
    {
        if (current == null || store.Cart.Count == 0) return;
        string address = deliveryAddress.Value.Trim();
        if (address.Length == 0)
        {
            deliveryAddress.Error = true;
            checkoutError.Text = "Enter a delivery address.";
            return;
        }
        try
        {
            var order = store.Checkout(current.Id, address);
            deliveryAddress.Value = current.Address;
            UpdateCartBadge();
            ShowPage(ordersPage);
            toast.Show($"Order placed successfully! Order #{order.OrderId} · {Ui.Money(order.TotalAmount)}", milliseconds: 4000);
        }
        catch (Exception ex)
        {
            checkoutError.Text = ex.Message;
        }
    }

    // ------------------------------------------------------------------ orders

    private void BuildOrdersPage()
    {
        ordersEmpty = MakeEmptyState("🧾", "No orders yet", "Once you place an order you can track it here.", "Start an order", () => ShowPage(menuPage));
        orderList.Resize += (_, _) => FitRows(orderList);
        ordersPage.Controls.Add(orderList);
        ordersPage.Controls.Add(ordersEmpty);
    }

    private void RefreshOrders()
    {
        ClearChildren(orderList);
        var orders = current?.OrderHistory.AsEnumerable().Reverse().ToList() ?? new List<FinalOrder>();
        orderList.SuspendLayout();
        foreach (var order in orders) orderList.Controls.Add(MakeOrderCard(order));
        orderList.ResumeLayout();
        FitRows(orderList);
        orderList.Visible = orders.Count > 0;
        ordersEmpty.Visible = orders.Count == 0;
    }

    private Control MakeOrderCard(FinalOrder order)
    {
        int width = Math.Max(Ui.S(500), orderList.ClientSize.Width - Ui.S(2));
        int pad = Ui.S(24), rowH = Ui.S(28);
        int itemsTop = Ui.S(168);
        int itemsBottom = itemsTop + order.Items.Count * rowH;
        var card = new RoundedPanel
        {
            Width = width,
            Height = itemsBottom + Ui.S(70),
            Margin = new Padding(0, 0, 0, Ui.S(16)),
        };

        var title = Ui.Text($"Order #{order.OrderId}", Ui.Font(13.5f, semibold: true), Ui.Ink);
        title.Location = new Point(pad, Ui.S(20));
        int count = order.Items.Sum(i => i.Quantity);
        var meta = Ui.Text($"{count} {(count == 1 ? "item" : "items")} · Deliver to {order.DeliveryAddress}", Ui.Font(9.5f), Ui.Muted, autoSize: false);
        meta.SetBounds(pad, Ui.S(50), width - pad * 2 - Ui.S(140), Ui.S(22));
        meta.AutoEllipsis = true;
        meta.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        var badge = new StatusBadge(order.Status) { Anchor = AnchorStyles.Top | AnchorStyles.Right };
        badge.Location = new Point(width - pad - badge.Width, Ui.S(22));

        var track = new StatusTrack(order.Status) { Bounds = new Rectangle(pad, Ui.S(86), width - pad * 2, Ui.S(56)), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };

        var line1 = Ui.Divider();
        line1.SetBounds(pad, Ui.S(152), width - pad * 2, 1);
        line1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        card.Controls.AddRange(new Control[] { title, meta, badge, track, line1 });

        int y = itemsTop;
        foreach (var it in order.Items)
        {
            var label = Ui.Text($"{it.Quantity} × {it.Name}", Ui.Font(10f), Ui.Ink);
            label.Location = new Point(pad, y);
            var amount = Ui.Text(Ui.Money(it.LineTotal), Ui.Font(10f), Ui.Muted, autoSize: false);
            amount.TextAlign = ContentAlignment.TopRight;
            amount.SetBounds(width - pad - Ui.S(160), y, Ui.S(160), Ui.S(22));
            amount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            card.Controls.Add(label);
            card.Controls.Add(amount);
            y += rowH;
        }

        var line2 = Ui.Divider();
        line2.SetBounds(pad, itemsBottom + Ui.S(4), width - pad * 2, 1);
        line2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        var totalLabel = Ui.Text("Total incl. 12% tax and delivery", Ui.Font(10f), Ui.Muted);
        totalLabel.Location = new Point(pad, itemsBottom + Ui.S(24));
        var total = Ui.Text(Ui.Money(order.TotalAmount), Ui.Font(13f, semibold: true), Ui.Accent, autoSize: false);
        total.TextAlign = ContentAlignment.MiddleRight;
        total.SetBounds(width - pad - Ui.S(200), itemsBottom + Ui.S(16), Ui.S(200), Ui.S(36));
        total.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        card.Controls.AddRange(new Control[] { line2, totalLabel, total });
        return card;
    }

    // ------------------------------------------------------------------ account

    private void BuildAccountPage()
    {
        int cardW = Ui.S(660), pad = Ui.S(28);
        var card = new RoundedPanel { Bounds = new Rectangle(0, 0, cardW, Ui.S(468)) };

        accountAvatar = new Avatar { Bounds = new Rectangle(pad, pad, Ui.S(64), Ui.S(64)), Font = Ui.Font(18f, semibold: true) };
        accountTitle = Ui.Text("", Ui.Font(15f, semibold: true), Ui.Ink);
        accountTitle.Location = new Point(pad + Ui.S(82), Ui.S(32));
        accountSubtitle = Ui.Text("", Ui.Font(9.75f), Ui.Muted);
        accountSubtitle.Location = new Point(pad + Ui.S(84), Ui.S(66));
        var divider = Ui.Divider();
        divider.SetBounds(pad, Ui.S(116), cardW - pad * 2, 1);
        card.Controls.AddRange(new Control[] { accountAvatar, accountTitle, accountSubtitle, divider });

        int col = (cardW - pad * 2 - Ui.S(20)) / 2;
        (accName, accNameHint) = AddField(card, "Full name", "", NameHint, pad, Ui.S(136), col);
        (accEmail, accEmailHint) = AddField(card, "Email", "", EmailHint, pad + col + Ui.S(20), Ui.S(136), col);
        (accPhone, accPhoneHint) = AddField(card, "Phone", "", PhoneHint, pad, Ui.S(246), col);
        (accAddress, accAddressHint) = AddField(card, "Address", "", "Your default delivery address", pad + col + Ui.S(20), Ui.S(246), col);
        accPhone.Box.KeyPress += (_, e) => { if (!char.IsControl(e.KeyChar) && !char.IsAsciiDigit(e.KeyChar)) e.Handled = true; };

        var save = new PillButton { Text = "Save changes", Glyph = Ui.GlyphSave, Bounds = new Rectangle(pad, Ui.S(362), Ui.S(190), Ui.S(46)) };
        save.Click += (_, _) => SaveAccount();
        var discard = new PillButton
        {
            Text = "Discard",
            Fill = Ui.Card,
            HoverFill = Ui.Bg,
            TextColor = Ui.Ink,
            BorderColor = Ui.Line,
            Bounds = new Rectangle(pad + Ui.S(204), Ui.S(362), Ui.S(130), Ui.S(46)),
        };
        discard.Click += (_, _) => LoadAccount();
        var note = Ui.Text("Leave a field empty to keep what's there now.", Ui.Font(8.75f), Ui.Muted);
        note.Location = new Point(pad, Ui.S(422));
        card.Controls.AddRange(new Control[] { save, discard, note });

        accountPage.Controls.Add(card);
    }

    private void LoadAccount()
    {
        if (current == null) return;
        accountAvatar.Text = Initial(current.Name);
        accountTitle.Text = current.Name;
        accountSubtitle.Text = $"Customer ID {current.Id} · {current.OrderHistory.Count} {(current.OrderHistory.Count == 1 ? "order" : "orders")} so far";
        accName.Value = current.Name;
        accEmail.Value = current.Email;
        accPhone.Value = current.Phone;
        accAddress.Value = current.Address;
        foreach (var (f, h) in new[] { (accName, accNameHint), (accEmail, accEmailHint), (accPhone, accPhoneHint), (accAddress, accAddressHint) })
            Check(f, h, true, "");
    }

    private void SaveAccount()
    {
        if (current == null) return;
        string name = accName.Value.Trim(), email = accEmail.Value.Trim(), phone = accPhone.Value.Trim(), address = accAddress.Value.Trim();
        bool ok = Check(accName, accNameHint, name.Length == 0 || FoodStore.IsValidName(name), "Invalid name! Use only letters and spaces.");
        ok &= Check(accEmail, accEmailHint, email.Length == 0 || FoodStore.IsValidEmail(email), "Invalid email! It needs an @, letters and numbers.");
        ok &= Check(accPhone, accPhoneHint, phone.Length == 0 || FoodStore.IsValidPhone(phone), "Invalid phone number. Digits only.");
        if (!ok) return;

        try
        {
            store.UpdateCustomer(current, name, email, phone, address);
        }
        catch (Exception ex)
        {
            toast.Show("Couldn't save: " + ex.Message, error: true);
            return;
        }
        LoadAccount();
        UpdateUserArea();
        UpdateHeader();
        toast.Show("Account updated successfully!");
    }

    // ------------------------------------------------------------------ helpers

    private Panel MakeEmptyState(string emoji, string title, string text, string action, Action onAction)
    {
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = Ui.Bg, Visible = false };
        var box = new RoundedPanel { Size = new Size(Ui.S(420), Ui.S(290)) };
        var circle = new RoundedPanel { Fill = Ui.AccentSoft, BorderColor = Color.Empty, Radius = 40, Bounds = new Rectangle((box.Width - Ui.S(80)) / 2, Ui.S(32), Ui.S(80), Ui.S(80)) };
        var icon = Ui.Text(emoji, Ui.Emoji(24f), Ui.Accent, autoSize: false);
        icon.Dock = DockStyle.Fill;
        icon.TextAlign = ContentAlignment.MiddleCenter;
        circle.Controls.Add(icon);

        var heading = Ui.Text(title, Ui.Font(14f, semibold: true), Ui.Ink, autoSize: false);
        heading.TextAlign = ContentAlignment.MiddleCenter;
        heading.SetBounds(0, Ui.S(128), box.Width, Ui.S(32));
        var body = Ui.Text(text, Ui.Font(10f), Ui.Muted, autoSize: false);
        body.TextAlign = ContentAlignment.TopCenter;
        body.SetBounds(Ui.S(30), Ui.S(164), box.Width - Ui.S(60), Ui.S(44));
        var button = new PillButton { Text = action, Bounds = new Rectangle((box.Width - Ui.S(200)) / 2, Ui.S(216), Ui.S(200), Ui.S(44)) };
        button.Click += (_, _) => onAction();
        box.Controls.AddRange(new Control[] { circle, heading, body, button });
        panel.Controls.Add(box);
        panel.Resize += (_, _) => box.Location = new Point(Math.Max(0, (panel.ClientSize.Width - box.Width) / 2), Ui.S(30));
        return panel;
    }

    private static void FitRows(FlowLayoutPanel list)
    {
        int width = Math.Max(Ui.S(400), list.ClientSize.Width - Ui.S(2));
        foreach (Control c in list.Controls) c.Width = width;
    }

    private static void ClearChildren(Control parent)
    {
        var old = parent.Controls.Cast<Control>().ToList();
        parent.Controls.Clear();
        foreach (var c in old) c.Dispose();
    }

    private static string FirstName(string name)
    {
        var first = name.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? name;
        return first.Length == 0 ? first : char.ToUpper(first[0], CultureInfo.InvariantCulture) + first[1..];
    }

    private static string Initial(string name)
    {
        var trimmed = name.Trim();
        return trimmed.Length == 0 ? "?" : char.ToUpper(trimmed[0], CultureInfo.InvariantCulture).ToString();
    }
}
