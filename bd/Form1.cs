using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Npgsql;

namespace bd
{
    public partial class Form1 : Form
    {
        string connectionString = "Host=localhost;Port=5433;Database=exchanges;Username=postgres;Password=12345";

        TabControl tabControl;
        DataGridView dataGridView;
        Label lblStatus;
        TextBox txtSqlQuery;
        Button btnExecute;
        DataGridView dgvSqlResult;
        Label lblSqlStatus;

        public Form1()
        {
            InitializeComponent();
            CreateUI();
            TestConnection();
        }

        private void TestConnection()
        {
            try
            {
                using (NpgsqlConnection conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    lblStatus.Text = $"✅ Подключено к БД: {conn.Database} | {DateTime.Now}";
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "❌ Ошибка подключения!";
                MessageBox.Show($"Ошибка:\n{ex.Message}", "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreateUI()
        {
            this.Text = "Управление БД - Обмены жильем";
            this.Size = new Size(1200, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(18, 18, 28);

            Label lblTitle = new Label()
            {
                Text = "ОБМЕНЫ ЖИЛЬЯ",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 200, 255),
                Location = new Point(350, 10),
                Size = new Size(500, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblTitle);

            tabControl = new TabControl()
            {
                Location = new Point(10, 60),
                Size = new Size(1160, 600)
            };
            this.Controls.Add(tabControl);

            // ========== ВКЛАДКА 1: ТАБЛИЦЫ ==========
            TabPage tabTables = new TabPage("📋 ТАБЛИЦЫ");
            tabControl.Controls.Add(tabTables);

            Panel panelButtons = new Panel()
            {
                Location = new Point(5, 5),
                Size = new Size(1130, 140),
                BackColor = Color.FromArgb(30, 30, 45)
            };
            tabTables.Controls.Add(panelButtons);

            // ========== КНОПКИ ==========
            Button btnClients = CreateButton("КЛИЕНТЫ", 10, 10, 140, panelButtons, Color.FromArgb(0, 120, 200));
            Button btnClientsEditable = CreateButton("КЛИЕНТЫ_РЕДАКТ", 160, 10, 160, panelButtons, Color.FromArgb(0, 120, 200));
            Button btnDistricts = CreateButton("РАЙОНЫ", 330, 10, 140, panelButtons, Color.FromArgb(0, 120, 200));

            Button btnExchanges = CreateButton("ОБМЕНЫ", 10, 55, 140, panelButtons, Color.FromArgb(200, 100, 0));
            Button btnProperties = CreateButton("СВОЙСТВА", 160, 55, 140, panelButtons, Color.FromArgb(200, 100, 0));
            Button btnPropertyTypes = CreateButton("ТИПЫ_СВОЙСТВ", 310, 55, 160, panelButtons, Color.FromArgb(200, 100, 0));

            Button btnShowTables = CreateButton("ВСЕ ТАБЛИЦЫ", 10, 100, 140, panelButtons, Color.FromArgb(100, 100, 200));
            Button btnRefresh = CreateButton("ОБНОВИТЬ", 160, 100, 140, panelButtons, Color.FromArgb(100, 100, 200));

            dataGridView = new DataGridView()
            {
                Location = new Point(5, 155),
                Size = new Size(1130, 395),
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.FromArgb(40, 40, 55),
                BorderStyle = BorderStyle.Fixed3D,
                ForeColor = Color.White,
                GridColor = Color.FromArgb(70, 70, 90),
                DefaultCellStyle = new DataGridViewCellStyle() { BackColor = Color.FromArgb(50, 50, 65), ForeColor = Color.White, SelectionBackColor = Color.FromArgb(0, 120, 200) },
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle() { BackColor = Color.FromArgb(0, 80, 140), ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold) }
            };
            // Добавляем обработчик ошибки DataGridView
            dataGridView.DataError += DataGridView_DataError;
            tabTables.Controls.Add(dataGridView);

            // ========== ВКЛАДКА 2: SQL КОНСОЛЬ ==========
            TabPage tabSql = new TabPage("📝 SQL КОНСОЛЬ");
            tabControl.Controls.Add(tabSql);

            Label lblSqlQuery = new Label()
            {
                Text = "✏️ SQL ЗАПРОС:",
                Location = new Point(10, 15),
                Size = new Size(120, 25),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(200, 200, 220)
            };
            tabSql.Controls.Add(lblSqlQuery);

            txtSqlQuery = new TextBox()
            {
                Location = new Point(10, 45),
                Size = new Size(1130, 120),
                Multiline = true,
                ScrollBars = ScrollBars.Both,
                Font = new Font("Consolas", 10),
                BackColor = Color.FromArgb(30, 30, 40),
                ForeColor = Color.FromArgb(220, 220, 100)
            };
            tabSql.Controls.Add(txtSqlQuery);

            btnExecute = new Button()
            {
                Text = "▶ ВЫПОЛНИТЬ ЗАПРОС",
                Location = new Point(10, 175),
                Size = new Size(200, 40),
                BackColor = Color.FromArgb(0, 150, 100),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            tabSql.Controls.Add(btnExecute);

            Button btnClear = new Button()
            {
                Text = "🗑 ОЧИСТИТЬ",
                Location = new Point(220, 175),
                Size = new Size(150, 40),
                BackColor = Color.FromArgb(200, 60, 50),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            tabSql.Controls.Add(btnClear);

            Label lblResult = new Label()
            {
                Text = "📊 РЕЗУЛЬТАТ ЗАПРОСА:",
                Location = new Point(10, 225),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(200, 200, 220)
            };
            tabSql.Controls.Add(lblResult);

            dgvSqlResult = new DataGridView()
            {
                Location = new Point(10, 255),
                Size = new Size(1130, 300),
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.FromArgb(40, 40, 55),
                ForeColor = Color.White,
                GridColor = Color.FromArgb(70, 70, 90),
                DefaultCellStyle = new DataGridViewCellStyle() { BackColor = Color.FromArgb(50, 50, 65), ForeColor = Color.White, SelectionBackColor = Color.FromArgb(0, 120, 200) },
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle() { BackColor = Color.FromArgb(0, 80, 140), ForeColor = Color.White }
            };
            tabSql.Controls.Add(dgvSqlResult);

            lblSqlStatus = new Label()
            {
                Text = "✅ Готов к выполнению SQL запросов",
                Location = new Point(10, 560),
                Size = new Size(1130, 25),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(100, 200, 100)
            };
            tabSql.Controls.Add(lblSqlStatus);

            lblStatus = new Label()
            {
                Text = "✅ Готов к работе",
                Location = new Point(10, 670),
                Size = new Size(1160, 25),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.DarkGray
            };
            this.Controls.Add(lblStatus);

            // ========== НАСТРОЙКА СОБЫТИЙ ==========
            btnClients.Click += (s, e) => LoadTable("clients", "Клиенты");
            btnClientsEditable.Click += (s, e) => LoadTable("clients_editable", "Клиенты (редактируемые)");
            btnDistricts.Click += (s, e) => LoadTable("districts", "Районы");
            btnExchanges.Click += (s, e) => LoadTable("exchanges", "Обмены");
            btnProperties.Click += (s, e) => LoadTable("properties", "Свойства");
            btnPropertyTypes.Click += (s, e) => LoadTable("property_types", "Типы свойств");
            btnShowTables.Click += (s, e) => ShowAllTables();
            btnRefresh.Click += (s, e) => RefreshCurrentTab();
            btnExecute.Click += (s, e) => ExecuteSqlQuery();
            btnClear.Click += (s, e) => { txtSqlQuery.Clear(); dgvSqlResult.DataSource = null; lblSqlStatus.Text = "✅ Поле очищено"; };

            ShowAllTables();
        }

        // Обработчик ошибок DataGridView
        private void DataGridView_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            // Игнорируем ошибки форматирования (BYTEA, изображения и т.д.)
            if (e.Context == DataGridViewDataErrorContexts.Formatting ||
                e.Context == DataGridViewDataErrorContexts.Display)
            {
                e.ThrowException = false;
            }
        }

        private Button CreateButton(string text, int x, int y, int width, Panel panel, Color? backColor = null)
        {
            Button btn = new Button()
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, 38),
                BackColor = backColor ?? Color.FromArgb(70, 70, 100),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btn.FlatAppearance.BorderSize = 0;
            panel.Controls.Add(btn);
            return btn;
        }

        private void LoadTable(string tableName, string title)
        {
            string query;
            // Для таблицы clients_editable исключаем колонку с шифрованными данными (BYTEA)
            if (tableName == "clients_editable")
            {
                query = "SELECT name_client, work_address, district_id FROM clients_editable LIMIT 1000";
            }
            else
            {
                query = $"SELECT * FROM {tableName} LIMIT 1000";
            }
            LoadData(query, dataGridView, title);
        }

        private void ShowAllTables()
        {
            string query = @"
                SELECT 
                    table_name as Таблица,
                    table_schema as Схема
                FROM information_schema.tables 
                WHERE table_schema = 'public' 
                ORDER BY table_name";
            LoadData(query, dataGridView, "Список таблиц в БД");
        }

        private void RefreshCurrentTab()
        {
            ShowAllTables();
        }

        private void LoadData(string query, DataGridView grid, string title)
        {
            try
            {
                using (NpgsqlConnection conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    grid.DataSource = dt;
                    lblStatus.Text = $"✅ {title}: загружено {dt.Rows.Count} записей | {DateTime.Now:HH:mm:ss}";

                    if (dt.Rows.Count == 0)
                    {
                        lblStatus.Text = $"⚠️ {title}: нет данных | {DateTime.Now:HH:mm:ss}";
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных:\n{ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = $"❌ Ошибка: {ex.Message}";
            }
        }

        private void ExecuteSqlQuery()
        {
            string sqlQuery = txtSqlQuery.Text.Trim();

            if (string.IsNullOrWhiteSpace(sqlQuery))
            {
                MessageBox.Show("Введите SQL запрос!", "SQL Консоль",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (NpgsqlConnection conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    string upperQuery = sqlQuery.ToUpper().Trim();
                    bool isSelect = upperQuery.StartsWith("SELECT") || upperQuery.StartsWith("WITH");

                    if (isSelect)
                    {
                        NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(sqlQuery, conn);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvSqlResult.DataSource = dt;
                        lblSqlStatus.Text = $"✅ SELECT выполнен. Возвращено {dt.Rows.Count} строк | {DateTime.Now:HH:mm:ss}";
                    }
                    else
                    {
                        NpgsqlCommand cmd = new NpgsqlCommand(sqlQuery, conn);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        dgvSqlResult.DataSource = null;
                        lblSqlStatus.Text = $"✅ Запрос выполнен. Затронуто строк: {rowsAffected} | {DateTime.Now:HH:mm:ss}";
                        MessageBox.Show($"Запрос выполнен успешно!\nЗатронуто строк: {rowsAffected}",
                            "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка выполнения запроса:\n{ex.Message}", "SQL Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblSqlStatus.Text = $"❌ Ошибка: {ex.Message}";
            }
        }
    }
}