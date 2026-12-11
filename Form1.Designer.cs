namespace Schulplaner
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            labelTitel = new Label();
            labelSuche = new Label();
            textBoxSuche = new TextBox();
            buttonFilterZurücksetzen = new Button();
            buttonDuplizieren = new Button();
            labelWiederholung = new Label();
            comboBoxWiederholung = new ComboBox();
            labelWochen = new Label();
            numericUpDownWochen = new NumericUpDown();
            labelHinweis = new Label();
            labelName = new Label();
            labelFach = new Label();
            labelDatum = new Label();
            labelArt = new Label();
            labelFilter = new Label();
            labelKalender = new Label();
            labelTagesTermine = new Label();
            textBoxName = new TextBox();
            textBoxFach = new TextBox();
            dateTimePickerDatum = new DateTimePicker();
            comboBoxArt = new ComboBox();
            comboBoxFilter = new ComboBox();
            buttonHinzufügen = new Button();
            buttonBearbeiten = new Button();
            buttonLöschen = new Button();
            buttonStatus = new Button();
            buttonErinnerungen = new Button();
            buttonCsvExport = new Button();
            buttonSicherung = new Button();
            buttonSicherungLaden = new Button();
            buttonRückgängig = new Button();
            dataGridViewTermine = new DataGridView();
            spalteName = new DataGridViewTextBoxColumn();
            spalteFach = new DataGridViewTextBoxColumn();
            spalteDatum = new DataGridViewTextBoxColumn();
            spalteArt = new DataGridViewTextBoxColumn();
            spalteStatus = new DataGridViewTextBoxColumn();
            spalteNotiz = new DataGridViewTextBoxColumn();
            spaltePriorität = new DataGridViewTextBoxColumn();
            monthCalendarTermine = new MonthCalendar();
            tabTerminlisten = new TabControl();
            tabWoche = new TabPage();
            tabTag = new TabPage();
            labelWochenzeitraum = new Label();
            listBoxWochentermine = new ListBox();
            timerWochenuebersicht = new System.Windows.Forms.Timer(components);
            listBoxTagesTermine = new ListBox();
            comboBoxStatus = new ComboBox();
            label1 = new Label();
            labelNotiz = new Label();
            textBoxNotiz = new TextBox();
            labelOffen = new Label();
            labelErledigt = new Label();
            labelÜberfällig = new Label();
            labelPriorität = new Label();
            comboBoxPriorität = new ComboBox();
            labelPrioritätsFilter = new Label();
            comboBoxPrioritätsFilter = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTermine).BeginInit();
            SuspendLayout();
            // 
            // labelTitel
            // 
            labelTitel.AutoSize = true;
            labelTitel.Location = new Point(30, 20);
            labelTitel.Name = "labelTitel";
            labelTitel.Size = new Size(103, 25);
            labelTitel.TabIndex = 0;
            labelTitel.Text = "Schulplaner";
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Location = new Point(30, 98);
            labelName.Name = "labelName";
            labelName.Size = new Size(59, 25);
            labelName.TabIndex = 1;
            labelName.Text = "Name";
            // 
            // labelFach
            // 
            labelFach.AutoSize = true;
            labelFach.Location = new Point(30, 148);
            labelFach.Name = "labelFach";
            labelFach.Size = new Size(47, 25);
            labelFach.TabIndex = 3;
            labelFach.Text = "Fach";
            // 
            // labelDatum
            // 
            labelDatum.AutoSize = true;
            labelDatum.Location = new Point(30, 198);
            labelDatum.Name = "labelDatum";
            labelDatum.Size = new Size(66, 25);
            labelDatum.TabIndex = 5;
            labelDatum.Text = "Datum";
            // 
            // labelArt
            // 
            labelArt.AutoSize = true;
            labelArt.Location = new Point(30, 248);
            labelArt.Name = "labelArt";
            labelArt.Size = new Size(85, 25);
            labelArt.TabIndex = 7;
            labelArt.Text = "Terminart";
            // 
            // labelFilter
            // 
            labelFilter.AutoSize = true;
            labelFilter.Name = "labelFilter";
            labelFilter.Size = new Size(85, 25);
            labelFilter.TabIndex = 9;
            labelFilter.Text = "Terminart";
            // 
            // labelKalender
            // 
            labelKalender.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelKalender.AutoSize = true;
            labelKalender.Location = new Point(820, 55);
            labelKalender.Name = "labelKalender";
            labelKalender.Size = new Size(80, 25);
            labelKalender.TabIndex = 18;
            labelKalender.Text = "Kalender";
            // 
            // labelTagesTermine
            // 
            labelTagesTermine.AutoSize = true;
            labelTagesTermine.Dock = DockStyle.Top;
            labelTagesTermine.Name = "labelTagesTermine";
            labelTagesTermine.Size = new Size(248, 25);
            labelTagesTermine.TabIndex = 19;
            labelTagesTermine.Text = "Termine am ausgewählten Tag";
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(140, 95);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(290, 31);
            textBoxName.TabIndex = 2;
            // 
            // textBoxFach
            // 
            textBoxFach.Location = new Point(140, 145);
            textBoxFach.Name = "textBoxFach";
            textBoxFach.Size = new Size(290, 31);
            textBoxFach.TabIndex = 4;
            // 
            // dateTimePickerDatum
            // 
            dateTimePickerDatum.Format = DateTimePickerFormat.Short;
            dateTimePickerDatum.Location = new Point(140, 195);
            dateTimePickerDatum.Name = "dateTimePickerDatum";
            dateTimePickerDatum.Size = new Size(290, 31);
            dateTimePickerDatum.TabIndex = 6;
            // 
            // comboBoxArt
            // 
            comboBoxArt.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxArt.FormattingEnabled = true;
            comboBoxArt.Items.AddRange(new object[] { "Prüfung", "Hausaufgabe", "Anderer Termin" });
            comboBoxArt.Location = new Point(140, 245);
            comboBoxArt.Name = "comboBoxArt";
            comboBoxArt.Size = new Size(290, 33);
            comboBoxArt.TabIndex = 8;
            // 
            // comboBoxFilter
            // 
            comboBoxFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxFilter.FormattingEnabled = true;
            comboBoxFilter.Items.AddRange(new object[] { "Alle", "Prüfung", "Hausaufgabe", "Anderer Termin" });
            comboBoxFilter.Name = "comboBoxFilter";
            comboBoxFilter.TabIndex = 10;
            // 
            // buttonHinzufügen
            // 
            buttonHinzufügen.Location = new Point(140, 350);
            buttonHinzufügen.Name = "buttonHinzufügen";
            buttonHinzufügen.Size = new Size(120, 38);
            buttonHinzufügen.TabIndex = 11;
            buttonHinzufügen.Text = "Hinzufügen";
            buttonHinzufügen.Click += buttonHinzufügen_Click;
            // 
            // buttonBearbeiten
            // 
            buttonBearbeiten.Name = "buttonBearbeiten";
            buttonBearbeiten.Size = new Size(120, 38);
            buttonBearbeiten.TabIndex = 12;
            buttonBearbeiten.Text = "Ändern";
            buttonBearbeiten.Click += buttonBearbeiten_Click;
            // 
            // buttonLöschen
            // 
            buttonLöschen.Location = new Point(400, 350);
            buttonLöschen.Name = "buttonLöschen";
            buttonLöschen.Size = new Size(120, 38);
            buttonLöschen.TabIndex = 13;
            buttonLöschen.Text = "Löschen";
            buttonLöschen.Click += buttonLöschen_Click;
            // 
            // buttonStatus
            // 
            buttonStatus.Name = "buttonStatus";
            buttonStatus.Size = new Size(120, 38);
            buttonStatus.TabIndex = 14;
            buttonStatus.Text = "Status ändern";
            buttonStatus.Click += buttonStatus_Click;
            // 
            // buttonErinnerungen
            // 
            buttonErinnerungen.Name = "buttonErinnerungen";
            buttonErinnerungen.Size = new Size(130, 38);
            buttonErinnerungen.TabIndex = 15;
            buttonErinnerungen.Text = "Erinnerungen";
            buttonErinnerungen.Click += buttonErinnerungen_Click;
            buttonCsvExport.Name = "buttonCsvExport";
            buttonCsvExport.Size = new Size(100, 38);
            buttonCsvExport.TabIndex = 28;
            buttonCsvExport.Text = "CSV-Export";
            buttonCsvExport.Click += buttonCsvExport_Click;
            buttonSicherung.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonSicherung.Location = new Point(900, 14);
            buttonSicherung.Name = "buttonSicherung";
            buttonSicherung.Size = new Size(190, 38);
            buttonSicherung.TabIndex = 34;
            buttonSicherung.Text = "Sicherung speichern";
            buttonSicherung.Click += buttonSicherung_Click;
            buttonSicherungLaden.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonSicherungLaden.Location = new Point(710, 14);
            buttonSicherungLaden.Name = "buttonSicherungLaden";
            buttonSicherungLaden.Size = new Size(180, 38);
            buttonSicherungLaden.TabIndex = 35;
            buttonSicherungLaden.Text = "Sicherung laden";
            buttonSicherungLaden.Click += buttonSicherungLaden_Click;
            buttonRückgängig.Enabled = false;
            buttonRückgängig.Location = new Point(600, 401);
            buttonRückgängig.Name = "buttonRückgängig";
            buttonRückgängig.Size = new Size(190, 37);
            buttonRückgängig.TabIndex = 31;
            buttonRückgängig.Text = "Löschen rückgängig";
            buttonRückgängig.Click += buttonRückgängig_Click;
            // 
            // dataGridViewTermine
            // 
            dataGridViewTermine.AllowUserToAddRows = false;
            dataGridViewTermine.AllowUserToDeleteRows = false;
            dataGridViewTermine.AllowUserToResizeColumns = false;
            dataGridViewTermine.AllowUserToResizeRows = false;
            dataGridViewTermine.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewTermine.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewTermine.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewTermine.Columns.AddRange(new DataGridViewColumn[] { spalteName, spalteFach, spalteDatum, spalteArt, spalteStatus, spalteNotiz, spaltePriorität });
            dataGridViewTermine.MultiSelect = false;
            dataGridViewTermine.Name = "dataGridViewTermine";
            dataGridViewTermine.ReadOnly = true;
            dataGridViewTermine.RowHeadersVisible = false;
            dataGridViewTermine.RowHeadersWidth = 62;
            dataGridViewTermine.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewTermine.TabIndex = 16;
            // 
            // spalteName
            // 
            spalteName.FillWeight = 24F;
            spalteName.HeaderText = "Name";
            spalteName.MinimumWidth = 8;
            spalteName.Name = "spalteName";
            spalteName.ReadOnly = true;
            spalteName.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // spalteFach
            // 
            spalteFach.FillWeight = 18F;
            spalteFach.HeaderText = "Fach";
            spalteFach.MinimumWidth = 8;
            spalteFach.Name = "spalteFach";
            spalteFach.ReadOnly = true;
            spalteFach.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // spalteDatum
            // 
            dataGridViewCellStyle1.Format = "dd.MM.yyyy";
            spalteDatum.DefaultCellStyle = dataGridViewCellStyle1;
            spalteDatum.FillWeight = 16F;
            spalteDatum.HeaderText = "Datum";
            spalteDatum.MinimumWidth = 8;
            spalteDatum.Name = "spalteDatum";
            spalteDatum.ReadOnly = true;
            spalteDatum.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // spalteArt
            // 
            spalteArt.FillWeight = 22F;
            spalteArt.HeaderText = "Terminart";
            spalteArt.MinimumWidth = 8;
            spalteArt.Name = "spalteArt";
            spalteArt.ReadOnly = true;
            spalteArt.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // spalteStatus
            // 
            spalteStatus.FillWeight = 20F;
            spalteStatus.HeaderText = "Status";
            spalteStatus.MinimumWidth = 8;
            spalteStatus.Name = "spalteStatus";
            spalteStatus.ReadOnly = true;
            spalteStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
            spalteNotiz.FillWeight = 25F;
            spalteNotiz.HeaderText = "Notiz";
            spalteNotiz.MinimumWidth = 8;
            spalteNotiz.Name = "spalteNotiz";
            spalteNotiz.ReadOnly = true;
            spalteNotiz.SortMode = DataGridViewColumnSortMode.NotSortable;
            spaltePriorität.FillWeight = 18F;
            spaltePriorität.HeaderText = "Priorität";
            spaltePriorität.MinimumWidth = 8;
            spaltePriorität.Name = "spaltePriorität";
            spaltePriorität.ReadOnly = true;
            spaltePriorität.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // monthCalendarTermine
            // 
            monthCalendarTermine.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            monthCalendarTermine.Location = new Point(820, 95);
            monthCalendarTermine.MaxSelectionCount = 1;
            monthCalendarTermine.Name = "monthCalendarTermine";
            monthCalendarTermine.TabIndex = 17;
            // 
            // tabTerminlisten
            // 
            tabTerminlisten.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            tabTerminlisten.Controls.Add(tabWoche);
            tabTerminlisten.Controls.Add(tabTag);
            tabTerminlisten.Location = new Point(820, 365);
            tabTerminlisten.Name = "tabTerminlisten";
            tabTerminlisten.SelectedIndex = 0;
            tabTerminlisten.TabIndex = 20;
            // 
            // tabWoche
            // 
            tabWoche.Controls.Add(listBoxWochentermine);
            tabWoche.Controls.Add(labelWochenzeitraum);
            tabWoche.Name = "tabWoche";
            tabWoche.Padding = new Padding(4);
            tabWoche.Text = "Woche";
            tabWoche.UseVisualStyleBackColor = true;
            // 
            // tabTag
            // 
            tabTag.Controls.Add(listBoxTagesTermine);
            tabTag.Controls.Add(labelTagesTermine);
            tabTag.Name = "tabTag";
            tabTag.Padding = new Padding(4);
            tabTag.Text = "Tag";
            tabTag.UseVisualStyleBackColor = true;
            // 
            // labelWochenzeitraum
            // 
            labelWochenzeitraum.AutoSize = true;
            labelWochenzeitraum.Dock = DockStyle.Top;
            labelWochenzeitraum.Name = "labelWochenzeitraum";
            labelWochenzeitraum.Padding = new Padding(0, 0, 0, 4);
            // 
            // listBoxWochentermine
            // 
            listBoxWochentermine.AccessibleName = "Offene Termine der nächsten sieben Tage";
            listBoxWochentermine.Dock = DockStyle.Fill;
            listBoxWochentermine.HorizontalScrollbar = true;
            listBoxWochentermine.IntegralHeight = false;
            listBoxWochentermine.Name = "listBoxWochentermine";
            listBoxWochentermine.TabIndex = 0;
            // 
            // listBoxTagesTermine
            // 
            listBoxTagesTermine.Dock = DockStyle.Fill;
            listBoxTagesTermine.FormattingEnabled = true;
            listBoxTagesTermine.HorizontalScrollbar = true;
            listBoxTagesTermine.IntegralHeight = false;
            listBoxTagesTermine.ItemHeight = 25;
            listBoxTagesTermine.Name = "listBoxTagesTermine";
            listBoxTagesTermine.TabIndex = 0;
            // 
            // timerWochenuebersicht
            // 
            timerWochenuebersicht.Enabled = true;
            timerWochenuebersicht.Interval = 60000;
            // 
            // comboBoxStatus
            // 
            comboBoxStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxStatus.FormattingEnabled = true;
            comboBoxStatus.Items.AddRange(new object[] { "Alle", "Offen", "Erledigt" });
            comboBoxStatus.Name = "comboBoxStatus";
            comboBoxStatus.TabIndex = 21;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Name = "label1";
            label1.Size = new Size(60, 25);
            label1.TabIndex = 22;
            label1.Text = "Status";
            label1.Click += label1_Click;
            labelNotiz.AutoSize = true;
            labelNotiz.Location = new Point(450, 65);
            labelNotiz.Name = "labelNotiz";
            labelNotiz.Size = new Size(52, 25);
            labelNotiz.TabIndex = 23;
            labelNotiz.Text = "Notiz";
            textBoxNotiz.Location = new Point(450, 95);
            textBoxNotiz.Multiline = true;
            textBoxNotiz.Name = "textBoxNotiz";
            textBoxNotiz.ScrollBars = ScrollBars.Vertical;
            textBoxNotiz.Size = new Size(340, 130);
            textBoxNotiz.TabIndex = 24;
            labelPriorität.AutoSize = true;
            labelPriorität.Location = new Point(450, 248);
            labelPriorität.Name = "labelPriorität";
            labelPriorität.Size = new Size(78, 25);
            labelPriorität.TabIndex = 29;
            labelPriorität.Text = "Priorität";
            comboBoxPriorität.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxPriorität.FormattingEnabled = true;
            comboBoxPriorität.Items.AddRange(new object[] { "Niedrig", "Mittel", "Hoch" });
            comboBoxPriorität.Location = new Point(530, 245);
            comboBoxPriorität.Name = "comboBoxPriorität";
            comboBoxPriorität.SelectedIndex = 1;
            comboBoxPriorität.Size = new Size(260, 33);
            comboBoxPriorität.TabIndex = 30;
            labelPrioritätsFilter.AutoSize = true;
            labelPrioritätsFilter.Location = new Point(490, 301);
            labelPrioritätsFilter.Name = "labelPrioritätsFilter";
            labelPrioritätsFilter.Size = new Size(78, 25);
            labelPrioritätsFilter.TabIndex = 33;
            labelPrioritätsFilter.Text = "Priorität";
            comboBoxPrioritätsFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxPrioritätsFilter.FormattingEnabled = true;
            comboBoxPrioritätsFilter.Items.AddRange(new object[] { "Alle", "Niedrig", "Mittel", "Hoch" });
            comboBoxPrioritätsFilter.Location = new Point(565, 298);
            comboBoxPrioritätsFilter.Name = "comboBoxPrioritätsFilter";
            comboBoxPrioritätsFilter.Size = new Size(225, 33);
            comboBoxPrioritätsFilter.TabIndex = 32;
            labelOffen.AutoSize = true;
            labelOffen.Name = "labelOffen";
            labelOffen.Size = new Size(79, 25);
            labelOffen.TabIndex = 25;
            labelOffen.Text = "Offen: 0";
            labelErledigt.AutoSize = true;
            labelErledigt.Name = "labelErledigt";
            labelErledigt.Size = new Size(96, 25);
            labelErledigt.TabIndex = 26;
            labelErledigt.Text = "Erledigt: 0";
            labelÜberfällig.AutoSize = true;
            labelÜberfällig.Location = new Point(390, 410);
            labelÜberfällig.Name = "labelÜberfällig";
            labelÜberfällig.Size = new Size(118, 25);
            labelÜberfällig.TabIndex = 27;
            labelÜberfällig.Text = "Überfällig: 0";
            // 
            // Form1
            // 
            labelSuche.Text = "Suche";
            labelSuche.Location = new Point(30, 60);
            labelSuche.AutoSize = true;
            textBoxSuche.Name = "textBoxSuche";
            textBoxSuche.Location = new Point(140, 60);
            textBoxSuche.Size = new Size(290, 31);
            textBoxSuche.PlaceholderText = "Name oder Fach";
            textBoxSuche.TabIndex = 1;
            buttonFilterZurücksetzen.Name = "buttonFilterZurücksetzen";
            buttonFilterZurücksetzen.Text = "Filter zurücksetzen";
            buttonFilterZurücksetzen.Location = new Point(620, 340);
            buttonFilterZurücksetzen.Size = new Size(170, 38);
            buttonFilterZurücksetzen.Click += buttonFilterZurücksetzen_Click;
            buttonDuplizieren.Name = "buttonDuplizieren";
            buttonDuplizieren.Text = "Duplizieren";
            buttonDuplizieren.Location = new Point(140, 445);
            buttonDuplizieren.Size = new Size(180, 38);
            buttonDuplizieren.Click += buttonDuplizieren_Click;
            labelWiederholung.Text = "Wiederholung";
            labelWiederholung.AutoSize = true;
            labelWiederholung.Location = new Point(30, 295);
            comboBoxWiederholung.Name = "comboBoxWiederholung";
            comboBoxWiederholung.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxWiederholung.Items.AddRange(new object[] { "Einmalig", "Wöchentlich" });
            comboBoxWiederholung.Location = new Point(175, 290);
            comboBoxWiederholung.Size = new Size(170, 33);
            labelWochen.Text = "Wochen inkl. Start";
            labelWochen.AutoSize = true;
            labelWochen.Location = new Point(365, 295);
            numericUpDownWochen.Name = "numericUpDownWochen";
            numericUpDownWochen.Location = new Point(545, 290);
            numericUpDownWochen.Minimum = 1;
            numericUpDownWochen.Maximum = 52;
            numericUpDownWochen.Value = 1;
            numericUpDownWochen.Enabled = false;
            numericUpDownWochen.Size = new Size(80, 31);
            labelHinweis.Name = "labelHinweis";
            labelHinweis.Location = new Point(30, 775);
            labelHinweis.Size = new Size(760, 25);
            labelHinweis.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            labelFilter.Location = new Point(30, 345);
            comboBoxFilter.Location = new Point(135, 340);
            comboBoxFilter.Size = new Size(100, 33);
            label1.Location = new Point(245, 345);
            comboBoxStatus.Location = new Point(310, 340);
            comboBoxStatus.Size = new Size(100, 33);
            labelPrioritätsFilter.Location = new Point(420, 345);
            comboBoxPrioritätsFilter.Location = new Point(500, 340);
            comboBoxPrioritätsFilter.Size = new Size(100, 33);
            buttonHinzufügen.Location = new Point(140, 400);
            buttonBearbeiten.Location = new Point(270, 400);
            buttonLöschen.Location = new Point(400, 400);
            buttonStatus.Location = new Point(530, 400);
            buttonErinnerungen.Location = new Point(660, 400);
            buttonCsvExport.Location = new Point(30, 400);
            buttonRückgängig.Location = new Point(335, 445);
            labelOffen.Location = new Point(30, 495);
            labelErledigt.Location = new Point(200, 495);
            labelÜberfällig.Location = new Point(390, 495);
            dataGridViewTermine.Location = new Point(30, 530);
            dataGridViewTermine.Size = new Size(760, 230);
            tabTerminlisten.Size = new Size(270, 395);
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1120, 810);
            Controls.Add(labelSuche);
            Controls.Add(textBoxSuche);
            Controls.Add(buttonFilterZurücksetzen);
            Controls.Add(buttonDuplizieren);
            Controls.Add(labelWiederholung);
            Controls.Add(comboBoxWiederholung);
            Controls.Add(labelWochen);
            Controls.Add(numericUpDownWochen);
            Controls.Add(labelHinweis);
            Controls.Add(buttonSicherungLaden);
            Controls.Add(comboBoxPrioritätsFilter);
            Controls.Add(labelPrioritätsFilter);
            Controls.Add(buttonRückgängig);
            Controls.Add(comboBoxPriorität);
            Controls.Add(labelPriorität);
            Controls.Add(labelÜberfällig);
            Controls.Add(labelErledigt);
            Controls.Add(labelOffen);
            Controls.Add(textBoxNotiz);
            Controls.Add(labelNotiz);
            Controls.Add(label1);
            Controls.Add(comboBoxStatus);
            Controls.Add(tabTerminlisten);
            Controls.Add(monthCalendarTermine);
            Controls.Add(dataGridViewTermine);
            Controls.Add(buttonErinnerungen);
            Controls.Add(buttonCsvExport);
            Controls.Add(buttonSicherung);
            Controls.Add(buttonStatus);
            Controls.Add(buttonLöschen);
            Controls.Add(buttonBearbeiten);
            Controls.Add(buttonHinzufügen);
            Controls.Add(comboBoxFilter);
            Controls.Add(comboBoxArt);
            Controls.Add(dateTimePickerDatum);
            Controls.Add(textBoxFach);
            Controls.Add(textBoxName);
            Controls.Add(labelKalender);
            Controls.Add(labelFilter);
            Controls.Add(labelArt);
            Controls.Add(labelDatum);
            Controls.Add(labelFach);
            Controls.Add(labelName);
            Controls.Add(labelTitel);
            Name = "Form1";
            Text = "Schulplaner";
            ((System.ComponentModel.ISupportInitialize)dataGridViewTermine).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label labelSuche;
        private TextBox textBoxSuche;
        private Button buttonFilterZurücksetzen;
        private Button buttonDuplizieren;
        private Label labelWiederholung;
        private ComboBox comboBoxWiederholung;
        private Label labelWochen;
        private NumericUpDown numericUpDownWochen;
        private Label labelHinweis;

        private Label labelTitel;
        private Label labelName;
        private Label labelFach;
        private Label labelDatum;
        private Label labelArt;
        private Label labelFilter;
        private Label labelKalender;
        private Label labelTagesTermine;
        private TextBox textBoxName;
        private TextBox textBoxFach;
        private DateTimePicker dateTimePickerDatum;
        private ComboBox comboBoxArt;
        private ComboBox comboBoxFilter;
        private Button buttonHinzufügen;
        private Button buttonBearbeiten;
        private Button buttonLöschen;
        private Button buttonStatus;
        private Button buttonErinnerungen;
        private Button buttonCsvExport;
        private Button buttonSicherung;
        private Button buttonSicherungLaden;
        private Button buttonRückgängig;
        private DataGridView dataGridViewTermine;
        private DataGridViewTextBoxColumn spalteName;
        private DataGridViewTextBoxColumn spalteFach;
        private DataGridViewTextBoxColumn spalteDatum;
        private DataGridViewTextBoxColumn spalteArt;
        private DataGridViewTextBoxColumn spalteStatus;
        private DataGridViewTextBoxColumn spalteNotiz;
        private DataGridViewTextBoxColumn spaltePriorität;
        private MonthCalendar monthCalendarTermine;
        private TabControl tabTerminlisten;
        private TabPage tabWoche;
        private TabPage tabTag;
        private Label labelWochenzeitraum;
        private ListBox listBoxWochentermine;
        private System.Windows.Forms.Timer timerWochenuebersicht;
        private ListBox listBoxTagesTermine;
        private ComboBox comboBoxStatus;
        private Label label1;
        private Label labelNotiz;
        private TextBox textBoxNotiz;
        private Label labelOffen;
        private Label labelErledigt;
        private Label labelÜberfällig;
        private Label labelPriorität;
        private ComboBox comboBoxPriorität;
        private Label labelPrioritätsFilter;
        private ComboBox comboBoxPrioritätsFilter;
    }
}
