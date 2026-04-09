using Restaurant.Deserialization;

namespace Restaurant.Forms
{
    public class Form1 : Form
    {

        private RestaurantData? restaurantData;
        private TreeView? tree;
        private Label? infoLabel;
        private Button? uploadButton;
        private PictureBox? logoPictureBox;
        public Form1()
        {
            Build();
        }

        private void ApplyButtonStyle(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.UseVisualStyleBackColor = false;

            button.BackColor = Color.White;
            button.ForeColor = Color.Black;

            button.FlatAppearance.BorderColor = Color.Black;
            button.FlatAppearance.BorderSize = 1;

            button.FlatAppearance.MouseOverBackColor = Color.White;
            button.FlatAppearance.MouseDownBackColor = Color.White;

            button.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            button.Cursor = Cursors.Hand;
            button.TabStop = false;
        }

        private void UploadButton_Click(object? sender, EventArgs e)
        {
            using var openFileDialog = new OpenFileDialog();

            openFileDialog.Title = "Выберите файл данных";

            openFileDialog.InitialDirectory = $"{Directory.GetCurrentDirectory()}\\..\\..\\..\\data";

            openFileDialog.Filter =
                "Файлы данных (*.json;*.xml)|*.json;*.xml|" +
                "JSON files (*.json)|*.json|" +
                "XML files (*.xml)|*.xml|" +
                "All files (*.*)|*.*";

            openFileDialog.FilterIndex = 1;
            openFileDialog.RestoreDirectory = true;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    LoadRestaurantData(openFileDialog.FileName);
                    MessageBox.Show("Файл успешно загружен.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки файла:\n{ex.Message}");
                }
            }
        }

        private void LoadRestaurantData(string filePath)
        {
            var extension = Path.GetExtension(filePath).ToLower();

            switch (extension)
            {
                case ".json":
                    restaurantData = new RestaurantData(filePath);
                    break;

                case ".xml":
                    restaurantData = new RestaurantData(filePath);
                    break;

                default:
                    throw new Exception("Поддерживаются только файлы JSON и XML.");
            }

            if (tree == null || infoLabel == null || restaurantData == null)
                return;

            tree.Nodes.Clear();

            var restaurant = new TreeNode(restaurantData.Name);

            var tablesNode = new TreeNode("Столики");
            foreach (var t in restaurantData.Tables?.FreeTablesList ?? [])
                tablesNode.Nodes.Add(new TreeNode($"Столик {t.Number}") { Tag = t });

            var menuNode = new TreeNode("Меню");

            var mainDishesNode = new TreeNode("Основное меню");
            foreach (var d in restaurantData.Menu?.Dishes ?? [])
                mainDishesNode.Nodes.Add(new TreeNode(d.Name) { Tag = d });

            var kidsDishesNode = new TreeNode("Детское меню");
            foreach (var d in restaurantData.Menu?.KidsMenu ?? [])
                kidsDishesNode.Nodes.Add(new TreeNode(d.Name) { Tag = d });

            menuNode.Nodes.Add(mainDishesNode);
            menuNode.Nodes.Add(kidsDishesNode);

            var waitersNode = new TreeNode("Официанты");
            var seniorWaiterNode = new TreeNode("Гл.Официант");

            if (restaurantData.Waiters?.SeniorWaiter != null)
            {
                seniorWaiterNode.Nodes.Add(
                    new TreeNode($"{restaurantData.Waiters.SeniorWaiter.Name} {restaurantData.Waiters.SeniorWaiter.Surname}")
                    {
                        Tag = restaurantData.Waiters.SeniorWaiter
                    });
            }

            waitersNode.Nodes.Add(seniorWaiterNode);

            foreach (var w in restaurantData.Waiters?.WaitersList ?? [])
            {
                if (w.Id != restaurantData.Waiters?.SeniorWaiter?.Id)
                    waitersNode.Nodes.Add(new TreeNode($"{w.Name} {w.Surname}") { Tag = w });
            }

            restaurant.Nodes.Add(tablesNode);
            restaurant.Nodes.Add(menuNode);
            restaurant.Nodes.Add(waitersNode);

            tree.Nodes.Add(restaurant);
            restaurant.Expand();

            infoLabel.Text = $"Загружен файл:\n{filePath}\n\nВыберите элемент в дереве.";
        }

        private void Tree_AfterSelect(object? sender, TreeViewEventArgs e)
        {
            if (restaurantData == null || infoLabel == null)
                return;

            var node = e.Node;

            if (node.Text == restaurantData.Name)
            {
                infoLabel.Text = $"Ресторан: {restaurantData.Name}";
            }
            else if (node.Text == "Столики")
            {
                var t = restaurantData.Tables;
                if (t != null)
                {
                    infoLabel.Text =
                        $"Всего столиков: {t.TotalTables}\n" +
                        $"Свободных: {t.FreeTables}\n" +
                        $"Занятых: {t.OccupiedTables}\n" +
                        $"Доступна бронь: {(t.IsReservationAvailable ? "Да" : "Нет")}";
                }
            }
            else if (node.Tag is Table table)
            {
                infoLabel.Text =
                    $"Столик №{table.Number}\n" +
                    $"ID: {table.Id}\n" +
                    $"Вместимость: {table.Capacity} чел.\n" +
                    $"У окна: {(table.IsWindowSeat ? "Да" : "Нет")}\n" +
                    $"Статус: {table.Status}\n" +
                    $"Этаж: {table.Location?.Floor}\n" +
                    $"Зона: {table.Location?.Zone}";
            }
            else if (node.Text == "Меню")
            {
                var m = restaurantData.Menu;
                if (m != null)
                {
                    var types = string.Join(", ", m.AvailableMenuTypes ?? []);
                    infoLabel.Text =
                        $"Кухня сегодня: {m.MenuTypeToday}\n" +
                        $"Всего блюд: {m.TotalDishes}\n" +
                        $"Доступные кухни: {types}";
                }
            }
            else if (node.Text == "Основное меню" || node.Text == "Детское меню")
            {
                var dishes = node.Text == "Основное меню"
                    ? restaurantData.Menu?.Dishes
                    : restaurantData.Menu?.KidsMenu;

                var sb = new System.Text.StringBuilder();
                foreach (var d in dishes ?? [])
                    sb.AppendLine($"{d.Name} - {d.Price} руб., {d.Weight} г.");

                infoLabel.Text = sb.ToString();
            }
            else if (node.Tag is Dish dish)
            {
                infoLabel.Text =
                    $"Блюдо: {dish.Name}\n" +
                    $"Цена: {dish.Price} руб.\n" +
                    $"Вес: {dish.Weight} г.";
            }
            else if (node.Text == "Официанты")
            {
                var w = restaurantData.Waiters;
                if (w != null)
                {
                    var shifts = string.Join(", ", w.AvailableShifts ?? []);
                    infoLabel.Text =
                        $"Всего официантов: {w.TotalWaiters}\n" +
                        $"Смена сегодня: {w.ShiftToday}\n" +
                        $"Доступные смены: {shifts}\n\n" +
                        $"Старший официант: {w.SeniorWaiter?.Name} {w.SeniorWaiter?.Surname}\n" +
                        $"Смена: {w.SeniorWaiter?.Schedule?.Shift}, {w.SeniorWaiter?.Schedule?.Days}";
                }
            }
            else if (node.Tag is Waiter waiter)
            {
                infoLabel.Text =
                    $"Имя: {waiter.Name} {waiter.Surname}\n" +
                    $"ID: {waiter.Id}\n" +
                    $"Смена: {waiter.Schedule?.Shift}\n" +
                    $"Дни работы: {waiter.Schedule?.Days}";
            }
        }
        private void Build()
        {
            Text = "Restaurant";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1280, 760);
            FormBorderStyle = FormBorderStyle.None;

            var topPanel = new Panel();
            topPanel.Location = new Point(0, 0);
            topPanel.Size = new Size(1280, 100);
            topPanel.BackColor = Color.White;
            Controls.Add(topPanel);

            uploadButton = new Button();
            uploadButton.Text = "Загрузить файл";
            uploadButton.Location = new Point(250, 30);
            uploadButton.Size = new Size(200, 50);
            uploadButton.FlatStyle = FlatStyle.System;
            uploadButton.Click += UploadButton_Click;
            ApplyButtonStyle(uploadButton);
            topPanel.Controls.Add(uploadButton);

            var closeButton = new Button();
            closeButton.Text = "Закрыть";
            closeButton.Location = new Point(500, 30);
            closeButton.Size = new Size(200, 50);
            closeButton.FlatStyle = FlatStyle.System;
            closeButton.Click += (s, e) => this.Close();
            ApplyButtonStyle(closeButton);
            topPanel.Controls.Add(closeButton);

            logoPictureBox = new PictureBox();
            logoPictureBox.Location = new Point(10, 10);
            logoPictureBox.Size = new Size(100, 100);
            logoPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            logoPictureBox.BackColor = Color.White;
            string imagePath = $"{Directory.GetCurrentDirectory()}\\..\\..\\..\\img\\logo.png";
   
            logoPictureBox.Image = Image.FromFile(imagePath);
            topPanel.Controls.Add(logoPictureBox);

            tree = new TreeView();
            tree.Location = new Point(0, 100);
            tree.Size = new Size(250, 660);
            tree.BorderStyle = BorderStyle.None;
            tree.AfterSelect += Tree_AfterSelect;
            Controls.Add(tree);

            var infoPanel = new Panel();
            infoPanel.Location = new Point(250, 100);
            infoPanel.Size = new Size(1030, 660);
            infoPanel.BackColor = Color.White;
            Controls.Add(infoPanel);

            infoLabel = new Label();
            infoLabel.Location = new Point(20, 20);
            infoLabel.Size = new Size(990, 680);
            infoLabel.Font = new Font("Segoe UI", 12);
            infoLabel.Text = "Нажмите кнопку \"Загрузить файл\"";
            infoPanel.Controls.Add(infoLabel);
        }
    }
}