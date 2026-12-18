namespace Jaeger.Contable.WinForms.Forms {
    partial class ActivoFijoCatalogoForm {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.gridData = new System.Windows.Forms.DataGridView();
            this.Clave = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Tipo = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Descripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MontoOriginal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FecAdquisicion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NumSerie = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TipoCambio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.tabControls = new System.Windows.Forms.TabControl();
            this.tabPageGeneral = new System.Windows.Forms.TabPage();
            this.lblTipoCambio = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblVidaUtil = new System.Windows.Forms.Label();
            this.lblFechaAdquisicion = new System.Windows.Forms.Label();
            this.lblLocalizacion = new System.Windows.Forms.Label();
            this.lblMontoOriginalExt = new System.Windows.Forms.Label();
            this.lblDepartamento = new System.Windows.Forms.Label();
            this.lblTipoDeActivo = new System.Windows.Forms.Label();
            this.lblValorMercado = new System.Windows.Forms.Label();
            this.lblBandInm = new System.Windows.Forms.Label();
            this.lblMarca = new System.Windows.Forms.Label();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.lblObservaciones = new System.Windows.Forms.Label();
            this.lblMontoOriginal = new System.Windows.Forms.Label();
            this.lblSerie = new System.Windows.Forms.Label();
            this.numTipoCambio = new System.Windows.Forms.NumericUpDown();
            this.numVida = new System.Windows.Forms.NumericUpDown();
            this.lblPrefijo = new System.Windows.Forms.Label();
            this.dtFechaAdq = new System.Windows.Forms.DateTimePicker();
            this.numMontoOrigEx = new System.Windows.Forms.NumericUpDown();
            this.txtStatus = new System.Windows.Forms.TextBox();
            this.numDepto = new System.Windows.Forms.ComboBox();
            this.numValMer = new System.Windows.Forms.NumericUpDown();
            this.txtLocaliz = new System.Windows.Forms.TextBox();
            this.txtObserv = new System.Windows.Forms.TextBox();
            this.txtBand = new System.Windows.Forms.TextBox();
            this.numMontoOrig = new System.Windows.Forms.NumericUpDown();
            this.cmbTipo = new System.Windows.Forms.ComboBox();
            this.txtSerie = new System.Windows.Forms.TextBox();
            this.txtMarca = new System.Windows.Forms.TextBox();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.txtClave = new System.Windows.Forms.TextBox();
            this.tabPageDepreciacion = new System.Windows.Forms.TabPage();
            this.lblAcumuladaFiscal = new System.Windows.Forms.Label();
            this.lblDepresiacionAcumulada = new System.Windows.Forms.Label();
            this.lblMaxDeduccion = new System.Windows.Forms.Label();
            this.lblInicioDepFiscal = new System.Windows.Forms.Label();
            this.lblTasaDep = new System.Windows.Forms.Label();
            this.lblFechaEliminacion = new System.Windows.Forms.Label();
            this.lblTasaDepFiscal = new System.Windows.Forms.Label();
            this.lblInicioDep = new System.Windows.Forms.Label();
            this.lblMetodo = new System.Windows.Forms.Label();
            this.numDepFis = new System.Windows.Forms.NumericUpDown();
            this.numDepAcu = new System.Windows.Forms.NumericUpDown();
            this.dtIniDepFis = new System.Windows.Forms.DateTimePicker();
            this.numMaxDed = new System.Windows.Forms.NumericUpDown();
            this.dtFechaEliminacion = new System.Windows.Forms.DateTimePicker();
            this.numTasDep = new System.Windows.Forms.NumericUpDown();
            this.dtIniDep = new System.Windows.Forms.DateTimePicker();
            this.numTasDepFis = new System.Windows.Forms.NumericUpDown();
            this.txtMetDep = new System.Windows.Forms.TextBox();
            this.tabPageSeguro = new System.Windows.Forms.TabPage();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.lblCostoMantenimiento = new System.Windows.Forms.Label();
            this.lblDeducible = new System.Windows.Forms.Label();
            this.lblUltimoMantenimiento = new System.Windows.Forms.Label();
            this.lblMontoAsegurado = new System.Windows.Forms.Label();
            this.lblCompania = new System.Windows.Forms.Label();
            this.lblResponsable = new System.Windows.Forms.Label();
            this.lblVigencia = new System.Windows.Forms.Label();
            this.lblPeriodoMantenimiento = new System.Windows.Forms.Label();
            this.lblPrimaTotal = new System.Windows.Forms.Label();
            this.lblAgente = new System.Windows.Forms.Label();
            this.lblProximoMantenimiento = new System.Windows.Forms.Label();
            this.lblCobertura = new System.Windows.Forms.Label();
            this.numCostoMan = new System.Windows.Forms.NumericUpDown();
            this.lblPolizaSeguro = new System.Windows.Forms.Label();
            this.dtUltMan = new System.Windows.Forms.DateTimePicker();
            this.numDeducible = new System.Windows.Forms.NumericUpDown();
            this.txtResponsable = new System.Windows.Forms.TextBox();
            this.numMontoAseg = new System.Windows.Forms.NumericUpDown();
            this.dtVigencia = new System.Windows.Forms.DateTimePicker();
            this.numPeriodoMan = new System.Windows.Forms.NumericUpDown();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.numPrima = new System.Windows.Forms.NumericUpDown();
            this._dtProxMan = new System.Windows.Forms.DateTimePicker();
            this.txtCompAseg = new System.Windows.Forms.TextBox();
            this.txtCobertura = new System.Windows.Forms.TextBox();
            this.txtAgente = new System.Windows.Forms.TextBox();
            this.txtPolizaSeg = new System.Windows.Forms.TextBox();
            this.lblEjercicio = new System.Windows.Forms.Label();
            this.cmbEjercicio = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.gridData)).BeginInit();
            this.tabControls.SuspendLayout();
            this.tabPageGeneral.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTipoCambio)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numVida)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMontoOrigEx)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numValMer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMontoOrig)).BeginInit();
            this.tabPageDepreciacion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDepFis)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDepAcu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxDed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTasDep)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTasDepFis)).BeginInit();
            this.tabPageSeguro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCostoMan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDeducible)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMontoAseg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPeriodoMan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrima)).BeginInit();
            this.SuspendLayout();
            // 
            // gridData
            // 
            this.gridData.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridData.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Clave,
            this.Tipo,
            this.Descripcion,
            this.MontoOriginal,
            this.FecAdquisicion,
            this.Status,
            this.NumSerie,
            this.TipoCambio});
            this.gridData.Location = new System.Drawing.Point(14, 38);
            this.gridData.Name = "gridData";
            this.gridData.RowHeadersVisible = false;
            this.gridData.Size = new System.Drawing.Size(774, 170);
            this.gridData.TabIndex = 24;
            // 
            // Clave
            // 
            this.Clave.DataPropertyName = "Clave";
            this.Clave.HeaderText = "Clave";
            this.Clave.Name = "Clave";
            this.Clave.ReadOnly = true;
            // 
            // Tipo
            // 
            this.Tipo.DataPropertyName = "Tipo";
            this.Tipo.HeaderText = "Tipo";
            this.Tipo.Name = "Tipo";
            this.Tipo.ReadOnly = true;
            this.Tipo.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Tipo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // Descripcion
            // 
            this.Descripcion.DataPropertyName = "Descripcion";
            this.Descripcion.HeaderText = "Descripción";
            this.Descripcion.Name = "Descripcion";
            this.Descripcion.ReadOnly = true;
            // 
            // MontoOriginal
            // 
            this.MontoOriginal.DataPropertyName = "MontoOriginal";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle1.Format = "N2";
            this.MontoOriginal.DefaultCellStyle = dataGridViewCellStyle1;
            this.MontoOriginal.HeaderText = "Monto orig.";
            this.MontoOriginal.Name = "MontoOriginal";
            this.MontoOriginal.ReadOnly = true;
            // 
            // FecAdquisicion
            // 
            this.FecAdquisicion.DataPropertyName = "FecAdquisicion";
            this.FecAdquisicion.HeaderText = "Adquisición";
            this.FecAdquisicion.Name = "FecAdquisicion";
            this.FecAdquisicion.ReadOnly = true;
            // 
            // Status
            // 
            this.Status.DataPropertyName = "Status";
            this.Status.HeaderText = "Estatus";
            this.Status.Name = "Status";
            this.Status.ReadOnly = true;
            // 
            // NumSerie
            // 
            this.NumSerie.DataPropertyName = "NumSerie";
            this.NumSerie.HeaderText = "Serie";
            this.NumSerie.Name = "NumSerie";
            this.NumSerie.ReadOnly = true;
            // 
            // TipoCambio
            // 
            this.TipoCambio.DataPropertyName = "TipoCambio";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Format = "N6";
            this.TipoCambio.DefaultCellStyle = dataGridViewCellStyle2;
            this.TipoCambio.HeaderText = "T. cambio";
            this.TipoCambio.Name = "TipoCambio";
            this.TipoCambio.ReadOnly = true;
            // 
            // txtBuscar
            // 
            this.txtBuscar.Location = new System.Drawing.Point(230, 12);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(397, 20);
            this.txtBuscar.TabIndex = 23;
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Location = new System.Drawing.Point(184, 16);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(40, 13);
            this.lblBuscar.TabIndex = 22;
            this.lblBuscar.Text = "Buscar";
            // 
            // btnCerrar
            // 
            this.btnCerrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCerrar.Location = new System.Drawing.Point(713, 495);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(75, 23);
            this.btnCerrar.TabIndex = 34;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            // 
            // btnEliminar
            // 
            this.btnEliminar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnEliminar.Location = new System.Drawing.Point(176, 495);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(75, 23);
            this.btnEliminar.TabIndex = 33;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            // 
            // btnGuardar
            // 
            this.btnGuardar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnGuardar.Location = new System.Drawing.Point(95, 495);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(75, 23);
            this.btnGuardar.TabIndex = 32;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            // 
            // btnNuevo
            // 
            this.btnNuevo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnNuevo.Location = new System.Drawing.Point(14, 495);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(75, 23);
            this.btnNuevo.TabIndex = 31;
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.UseVisualStyleBackColor = true;
            // 
            // tabControls
            // 
            this.tabControls.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControls.Controls.Add(this.tabPageGeneral);
            this.tabControls.Controls.Add(this.tabPageDepreciacion);
            this.tabControls.Controls.Add(this.tabPageSeguro);
            this.tabControls.Location = new System.Drawing.Point(14, 214);
            this.tabControls.Name = "tabControls";
            this.tabControls.SelectedIndex = 0;
            this.tabControls.Size = new System.Drawing.Size(774, 274);
            this.tabControls.TabIndex = 35;
            // 
            // tabPageGeneral
            // 
            this.tabPageGeneral.Controls.Add(this.lblTipoCambio);
            this.tabPageGeneral.Controls.Add(this.lblStatus);
            this.tabPageGeneral.Controls.Add(this.lblVidaUtil);
            this.tabPageGeneral.Controls.Add(this.lblFechaAdquisicion);
            this.tabPageGeneral.Controls.Add(this.lblLocalizacion);
            this.tabPageGeneral.Controls.Add(this.lblMontoOriginalExt);
            this.tabPageGeneral.Controls.Add(this.lblDepartamento);
            this.tabPageGeneral.Controls.Add(this.lblTipoDeActivo);
            this.tabPageGeneral.Controls.Add(this.lblValorMercado);
            this.tabPageGeneral.Controls.Add(this.lblBandInm);
            this.tabPageGeneral.Controls.Add(this.lblMarca);
            this.tabPageGeneral.Controls.Add(this.lblDescripcion);
            this.tabPageGeneral.Controls.Add(this.lblObservaciones);
            this.tabPageGeneral.Controls.Add(this.lblMontoOriginal);
            this.tabPageGeneral.Controls.Add(this.lblSerie);
            this.tabPageGeneral.Controls.Add(this.numTipoCambio);
            this.tabPageGeneral.Controls.Add(this.numVida);
            this.tabPageGeneral.Controls.Add(this.lblPrefijo);
            this.tabPageGeneral.Controls.Add(this.dtFechaAdq);
            this.tabPageGeneral.Controls.Add(this.numMontoOrigEx);
            this.tabPageGeneral.Controls.Add(this.txtStatus);
            this.tabPageGeneral.Controls.Add(this.numDepto);
            this.tabPageGeneral.Controls.Add(this.numValMer);
            this.tabPageGeneral.Controls.Add(this.txtLocaliz);
            this.tabPageGeneral.Controls.Add(this.txtObserv);
            this.tabPageGeneral.Controls.Add(this.txtBand);
            this.tabPageGeneral.Controls.Add(this.numMontoOrig);
            this.tabPageGeneral.Controls.Add(this.cmbTipo);
            this.tabPageGeneral.Controls.Add(this.txtSerie);
            this.tabPageGeneral.Controls.Add(this.txtMarca);
            this.tabPageGeneral.Controls.Add(this.txtDescripcion);
            this.tabPageGeneral.Controls.Add(this.txtClave);
            this.tabPageGeneral.Location = new System.Drawing.Point(4, 22);
            this.tabPageGeneral.Name = "tabPageGeneral";
            this.tabPageGeneral.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageGeneral.Size = new System.Drawing.Size(766, 248);
            this.tabPageGeneral.TabIndex = 0;
            this.tabPageGeneral.Text = "General";
            this.tabPageGeneral.UseVisualStyleBackColor = true;
            // 
            // lblTipoCambio
            // 
            this.lblTipoCambio.AutoSize = true;
            this.lblTipoCambio.Location = new System.Drawing.Point(167, 120);
            this.lblTipoCambio.Name = "lblTipoCambio";
            this.lblTipoCambio.Size = new System.Drawing.Size(83, 13);
            this.lblTipoCambio.TabIndex = 21;
            this.lblTipoCambio.Text = "Tipo de cambio:";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(563, 66);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(40, 13);
            this.lblStatus.TabIndex = 21;
            this.lblStatus.Text = "Status:";
            // 
            // lblVidaUtil
            // 
            this.lblVidaUtil.AutoSize = true;
            this.lblVidaUtil.Location = new System.Drawing.Point(687, 120);
            this.lblVidaUtil.Name = "lblVidaUtil";
            this.lblVidaUtil.Size = new System.Drawing.Size(47, 13);
            this.lblVidaUtil.TabIndex = 21;
            this.lblVidaUtil.Text = "Vida útil:";
            // 
            // lblFechaAdquisicion
            // 
            this.lblFechaAdquisicion.AutoSize = true;
            this.lblFechaAdquisicion.Location = new System.Drawing.Point(16, 120);
            this.lblFechaAdquisicion.Name = "lblFechaAdquisicion";
            this.lblFechaAdquisicion.Size = new System.Drawing.Size(111, 13);
            this.lblFechaAdquisicion.TabIndex = 21;
            this.lblFechaAdquisicion.Text = "Fecha de adquisición:";
            // 
            // lblLocalizacion
            // 
            this.lblLocalizacion.AutoSize = true;
            this.lblLocalizacion.Location = new System.Drawing.Point(345, 67);
            this.lblLocalizacion.Name = "lblLocalizacion";
            this.lblLocalizacion.Size = new System.Drawing.Size(69, 13);
            this.lblLocalizacion.TabIndex = 21;
            this.lblLocalizacion.Text = "Localización:";
            // 
            // lblMontoOriginalExt
            // 
            this.lblMontoOriginalExt.AutoSize = true;
            this.lblMontoOriginalExt.Location = new System.Drawing.Point(417, 120);
            this.lblMontoOriginalExt.Name = "lblMontoOriginalExt";
            this.lblMontoOriginalExt.Size = new System.Drawing.Size(83, 13);
            this.lblMontoOriginalExt.TabIndex = 21;
            this.lblMontoOriginalExt.Text = "Monto orig. ext.:";
            // 
            // lblDepartamento
            // 
            this.lblDepartamento.AutoSize = true;
            this.lblDepartamento.Location = new System.Drawing.Point(163, 68);
            this.lblDepartamento.Name = "lblDepartamento";
            this.lblDepartamento.Size = new System.Drawing.Size(77, 13);
            this.lblDepartamento.TabIndex = 21;
            this.lblDepartamento.Text = "Departamento:";
            // 
            // lblTipoDeActivo
            // 
            this.lblTipoDeActivo.AutoSize = true;
            this.lblTipoDeActivo.Location = new System.Drawing.Point(163, 17);
            this.lblTipoDeActivo.Name = "lblTipoDeActivo";
            this.lblTipoDeActivo.Size = new System.Drawing.Size(78, 13);
            this.lblTipoDeActivo.TabIndex = 21;
            this.lblTipoDeActivo.Text = "Tipo de activo:";
            // 
            // lblValorMercado
            // 
            this.lblValorMercado.AutoSize = true;
            this.lblValorMercado.Location = new System.Drawing.Point(552, 120);
            this.lblValorMercado.Name = "lblValorMercado";
            this.lblValorMercado.Size = new System.Drawing.Size(93, 13);
            this.lblValorMercado.TabIndex = 21;
            this.lblValorMercado.Text = "Valor de mercado:";
            // 
            // lblBandInm
            // 
            this.lblBandInm.AutoSize = true;
            this.lblBandInm.Location = new System.Drawing.Point(678, 67);
            this.lblBandInm.Name = "lblBandInm";
            this.lblBandInm.Size = new System.Drawing.Size(57, 13);
            this.lblBandInm.TabIndex = 21;
            this.lblBandInm.Text = "Band inm.:";
            // 
            // lblMarca
            // 
            this.lblMarca.AutoSize = true;
            this.lblMarca.Location = new System.Drawing.Point(522, 17);
            this.lblMarca.Name = "lblMarca";
            this.lblMarca.Size = new System.Drawing.Size(40, 13);
            this.lblMarca.TabIndex = 21;
            this.lblMarca.Text = "Marca:";
            // 
            // lblDescripcion
            // 
            this.lblDescripcion.AutoSize = true;
            this.lblDescripcion.Location = new System.Drawing.Point(345, 17);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(66, 13);
            this.lblDescripcion.TabIndex = 21;
            this.lblDescripcion.Text = "Descripción:";
            // 
            // lblObservaciones
            // 
            this.lblObservaciones.AutoSize = true;
            this.lblObservaciones.Location = new System.Drawing.Point(16, 170);
            this.lblObservaciones.Name = "lblObservaciones";
            this.lblObservaciones.Size = new System.Drawing.Size(81, 13);
            this.lblObservaciones.TabIndex = 21;
            this.lblObservaciones.Text = "Observaciones:";
            // 
            // lblMontoOriginal
            // 
            this.lblMontoOriginal.AutoSize = true;
            this.lblMontoOriginal.Location = new System.Drawing.Point(282, 120);
            this.lblMontoOriginal.Name = "lblMontoOriginal";
            this.lblMontoOriginal.Size = new System.Drawing.Size(76, 13);
            this.lblMontoOriginal.TabIndex = 21;
            this.lblMontoOriginal.Text = "Monto original:";
            // 
            // lblSerie
            // 
            this.lblSerie.AutoSize = true;
            this.lblSerie.Location = new System.Drawing.Point(16, 68);
            this.lblSerie.Name = "lblSerie";
            this.lblSerie.Size = new System.Drawing.Size(34, 13);
            this.lblSerie.TabIndex = 21;
            this.lblSerie.Text = "Serie:";
            // 
            // numTipoCambio
            // 
            this.numTipoCambio.Location = new System.Drawing.Point(167, 136);
            this.numTipoCambio.Name = "numTipoCambio";
            this.numTipoCambio.Size = new System.Drawing.Size(109, 20);
            this.numTipoCambio.TabIndex = 22;
            // 
            // numVida
            // 
            this.numVida.Location = new System.Drawing.Point(687, 136);
            this.numVida.Name = "numVida";
            this.numVida.Size = new System.Drawing.Size(61, 20);
            this.numVida.TabIndex = 22;
            // 
            // lblPrefijo
            // 
            this.lblPrefijo.AutoSize = true;
            this.lblPrefijo.Location = new System.Drawing.Point(16, 17);
            this.lblPrefijo.Name = "lblPrefijo";
            this.lblPrefijo.Size = new System.Drawing.Size(37, 13);
            this.lblPrefijo.TabIndex = 21;
            this.lblPrefijo.Text = "Clave:";
            // 
            // dtFechaAdq
            // 
            this.dtFechaAdq.Location = new System.Drawing.Point(16, 136);
            this.dtFechaAdq.Name = "dtFechaAdq";
            this.dtFechaAdq.Size = new System.Drawing.Size(141, 20);
            this.dtFechaAdq.TabIndex = 22;
            // 
            // numMontoOrigEx
            // 
            this.numMontoOrigEx.Location = new System.Drawing.Point(417, 136);
            this.numMontoOrigEx.Name = "numMontoOrigEx";
            this.numMontoOrigEx.Size = new System.Drawing.Size(129, 20);
            this.numMontoOrigEx.TabIndex = 22;
            // 
            // txtStatus
            // 
            this.txtStatus.Location = new System.Drawing.Point(563, 82);
            this.txtStatus.Name = "txtStatus";
            this.txtStatus.Size = new System.Drawing.Size(109, 20);
            this.txtStatus.TabIndex = 22;
            // 
            // numDepto
            // 
            this.numDepto.Location = new System.Drawing.Point(163, 83);
            this.numDepto.Name = "numDepto";
            this.numDepto.Size = new System.Drawing.Size(176, 21);
            this.numDepto.TabIndex = 22;
            // 
            // numValMer
            // 
            this.numValMer.Location = new System.Drawing.Point(552, 136);
            this.numValMer.Name = "numValMer";
            this.numValMer.Size = new System.Drawing.Size(129, 20);
            this.numValMer.TabIndex = 22;
            // 
            // txtLocaliz
            // 
            this.txtLocaliz.Location = new System.Drawing.Point(345, 83);
            this.txtLocaliz.Name = "txtLocaliz";
            this.txtLocaliz.Size = new System.Drawing.Size(212, 20);
            this.txtLocaliz.TabIndex = 22;
            // 
            // txtObserv
            // 
            this.txtObserv.Location = new System.Drawing.Point(16, 186);
            this.txtObserv.Multiline = true;
            this.txtObserv.Name = "txtObserv";
            this.txtObserv.Size = new System.Drawing.Size(732, 40);
            this.txtObserv.TabIndex = 22;
            // 
            // txtBand
            // 
            this.txtBand.Location = new System.Drawing.Point(678, 83);
            this.txtBand.Name = "txtBand";
            this.txtBand.Size = new System.Drawing.Size(70, 20);
            this.txtBand.TabIndex = 22;
            // 
            // numMontoOrig
            // 
            this.numMontoOrig.Location = new System.Drawing.Point(282, 136);
            this.numMontoOrig.Name = "numMontoOrig";
            this.numMontoOrig.Size = new System.Drawing.Size(129, 20);
            this.numMontoOrig.TabIndex = 22;
            // 
            // cmbTipo
            // 
            this.cmbTipo.Location = new System.Drawing.Point(163, 33);
            this.cmbTipo.Name = "cmbTipo";
            this.cmbTipo.Size = new System.Drawing.Size(176, 21);
            this.cmbTipo.TabIndex = 22;
            // 
            // txtSerie
            // 
            this.txtSerie.Location = new System.Drawing.Point(16, 83);
            this.txtSerie.Name = "txtSerie";
            this.txtSerie.Size = new System.Drawing.Size(141, 20);
            this.txtSerie.TabIndex = 22;
            // 
            // txtMarca
            // 
            this.txtMarca.Location = new System.Drawing.Point(522, 33);
            this.txtMarca.Name = "txtMarca";
            this.txtMarca.Size = new System.Drawing.Size(226, 20);
            this.txtMarca.TabIndex = 22;
            // 
            // txtDescripcion
            // 
            this.txtDescripcion.Location = new System.Drawing.Point(345, 33);
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.Size = new System.Drawing.Size(171, 20);
            this.txtDescripcion.TabIndex = 22;
            // 
            // txtClave
            // 
            this.txtClave.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtClave.Location = new System.Drawing.Point(16, 33);
            this.txtClave.MaxLength = 16;
            this.txtClave.Name = "txtClave";
            this.txtClave.Size = new System.Drawing.Size(141, 20);
            this.txtClave.TabIndex = 22;
            // 
            // tabPageDepreciacion
            // 
            this.tabPageDepreciacion.Controls.Add(this.lblAcumuladaFiscal);
            this.tabPageDepreciacion.Controls.Add(this.lblDepresiacionAcumulada);
            this.tabPageDepreciacion.Controls.Add(this.lblMaxDeduccion);
            this.tabPageDepreciacion.Controls.Add(this.lblInicioDepFiscal);
            this.tabPageDepreciacion.Controls.Add(this.lblTasaDep);
            this.tabPageDepreciacion.Controls.Add(this.lblFechaEliminacion);
            this.tabPageDepreciacion.Controls.Add(this.lblTasaDepFiscal);
            this.tabPageDepreciacion.Controls.Add(this.lblInicioDep);
            this.tabPageDepreciacion.Controls.Add(this.lblMetodo);
            this.tabPageDepreciacion.Controls.Add(this.numDepFis);
            this.tabPageDepreciacion.Controls.Add(this.numDepAcu);
            this.tabPageDepreciacion.Controls.Add(this.dtIniDepFis);
            this.tabPageDepreciacion.Controls.Add(this.numMaxDed);
            this.tabPageDepreciacion.Controls.Add(this.dtFechaEliminacion);
            this.tabPageDepreciacion.Controls.Add(this.numTasDep);
            this.tabPageDepreciacion.Controls.Add(this.dtIniDep);
            this.tabPageDepreciacion.Controls.Add(this.numTasDepFis);
            this.tabPageDepreciacion.Controls.Add(this.txtMetDep);
            this.tabPageDepreciacion.Location = new System.Drawing.Point(4, 22);
            this.tabPageDepreciacion.Name = "tabPageDepreciacion";
            this.tabPageDepreciacion.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageDepreciacion.Size = new System.Drawing.Size(766, 248);
            this.tabPageDepreciacion.TabIndex = 1;
            this.tabPageDepreciacion.Text = "Depreciación";
            this.tabPageDepreciacion.UseVisualStyleBackColor = true;
            // 
            // lblAcumuladaFiscal
            // 
            this.lblAcumuladaFiscal.AutoSize = true;
            this.lblAcumuladaFiscal.Location = new System.Drawing.Point(597, 12);
            this.lblAcumuladaFiscal.Name = "lblAcumuladaFiscal";
            this.lblAcumuladaFiscal.Size = new System.Drawing.Size(115, 13);
            this.lblAcumuladaFiscal.TabIndex = 23;
            this.lblAcumuladaFiscal.Text = "Dep. acumulada fiscal:";
            // 
            // lblDepresiacionAcumulada
            // 
            this.lblDepresiacionAcumulada.AutoSize = true;
            this.lblDepresiacionAcumulada.Location = new System.Drawing.Point(481, 12);
            this.lblDepresiacionAcumulada.Name = "lblDepresiacionAcumulada";
            this.lblDepresiacionAcumulada.Size = new System.Drawing.Size(127, 13);
            this.lblDepresiacionAcumulada.TabIndex = 23;
            this.lblDepresiacionAcumulada.Text = "Depresiación acumulada:";
            // 
            // lblMaxDeduccion
            // 
            this.lblMaxDeduccion.AutoSize = true;
            this.lblMaxDeduccion.Location = new System.Drawing.Point(365, 12);
            this.lblMaxDeduccion.Name = "lblMaxDeduccion";
            this.lblMaxDeduccion.Size = new System.Drawing.Size(86, 13);
            this.lblMaxDeduccion.TabIndex = 24;
            this.lblMaxDeduccion.Text = "Máx. deducción:";
            // 
            // lblInicioDepFiscal
            // 
            this.lblInicioDepFiscal.AutoSize = true;
            this.lblInicioDepFiscal.Location = new System.Drawing.Point(133, 58);
            this.lblInicioDepFiscal.Name = "lblInicioDepFiscal";
            this.lblInicioDepFiscal.Size = new System.Drawing.Size(86, 13);
            this.lblInicioDepFiscal.TabIndex = 25;
            this.lblInicioDepFiscal.Text = "Inicio dep. fiscal:";
            // 
            // lblTasaDep
            // 
            this.lblTasaDep.AutoSize = true;
            this.lblTasaDep.Location = new System.Drawing.Point(133, 12);
            this.lblTasaDep.Name = "lblTasaDep";
            this.lblTasaDep.Size = new System.Drawing.Size(58, 13);
            this.lblTasaDep.TabIndex = 25;
            this.lblTasaDep.Text = "Tasa dep.:";
            // 
            // lblFechaEliminacion
            // 
            this.lblFechaEliminacion.AutoSize = true;
            this.lblFechaEliminacion.Location = new System.Drawing.Point(249, 58);
            this.lblFechaEliminacion.Name = "lblFechaEliminacion";
            this.lblFechaEliminacion.Size = new System.Drawing.Size(95, 13);
            this.lblFechaEliminacion.TabIndex = 26;
            this.lblFechaEliminacion.Text = "Fecha eliminación:";
            // 
            // lblTasaDepFiscal
            // 
            this.lblTasaDepFiscal.AutoSize = true;
            this.lblTasaDepFiscal.Location = new System.Drawing.Point(249, 12);
            this.lblTasaDepFiscal.Name = "lblTasaDepFiscal";
            this.lblTasaDepFiscal.Size = new System.Drawing.Size(85, 13);
            this.lblTasaDepFiscal.TabIndex = 26;
            this.lblTasaDepFiscal.Text = "Tasa dep. fiscal:";
            // 
            // lblInicioDep
            // 
            this.lblInicioDep.AutoSize = true;
            this.lblInicioDep.Location = new System.Drawing.Point(17, 58);
            this.lblInicioDep.Name = "lblInicioDep";
            this.lblInicioDep.Size = new System.Drawing.Size(59, 13);
            this.lblInicioDep.TabIndex = 27;
            this.lblInicioDep.Text = "Inicio dep.:";
            // 
            // lblMetodo
            // 
            this.lblMetodo.AutoSize = true;
            this.lblMetodo.Location = new System.Drawing.Point(17, 12);
            this.lblMetodo.Name = "lblMetodo";
            this.lblMetodo.Size = new System.Drawing.Size(46, 13);
            this.lblMetodo.TabIndex = 27;
            this.lblMetodo.Text = "Método:";
            // 
            // numDepFis
            // 
            this.numDepFis.Location = new System.Drawing.Point(597, 28);
            this.numDepFis.Name = "numDepFis";
            this.numDepFis.Size = new System.Drawing.Size(110, 20);
            this.numDepFis.TabIndex = 28;
            // 
            // numDepAcu
            // 
            this.numDepAcu.Location = new System.Drawing.Point(481, 28);
            this.numDepAcu.Name = "numDepAcu";
            this.numDepAcu.Size = new System.Drawing.Size(110, 20);
            this.numDepAcu.TabIndex = 28;
            // 
            // dtIniDepFis
            // 
            this.dtIniDepFis.Location = new System.Drawing.Point(133, 74);
            this.dtIniDepFis.Name = "dtIniDepFis";
            this.dtIniDepFis.Size = new System.Drawing.Size(110, 20);
            this.dtIniDepFis.TabIndex = 30;
            // 
            // numMaxDed
            // 
            this.numMaxDed.Location = new System.Drawing.Point(365, 28);
            this.numMaxDed.Name = "numMaxDed";
            this.numMaxDed.Size = new System.Drawing.Size(110, 20);
            this.numMaxDed.TabIndex = 29;
            // 
            // dtFechaEliminacion
            // 
            this.dtFechaEliminacion.Location = new System.Drawing.Point(249, 74);
            this.dtFechaEliminacion.Name = "dtFechaEliminacion";
            this.dtFechaEliminacion.Size = new System.Drawing.Size(110, 20);
            this.dtFechaEliminacion.TabIndex = 31;
            // 
            // numTasDep
            // 
            this.numTasDep.Location = new System.Drawing.Point(133, 28);
            this.numTasDep.Name = "numTasDep";
            this.numTasDep.Size = new System.Drawing.Size(110, 20);
            this.numTasDep.TabIndex = 30;
            // 
            // dtIniDep
            // 
            this.dtIniDep.Location = new System.Drawing.Point(17, 74);
            this.dtIniDep.Name = "dtIniDep";
            this.dtIniDep.Size = new System.Drawing.Size(110, 20);
            this.dtIniDep.TabIndex = 32;
            // 
            // numTasDepFis
            // 
            this.numTasDepFis.Location = new System.Drawing.Point(249, 28);
            this.numTasDepFis.Name = "numTasDepFis";
            this.numTasDepFis.Size = new System.Drawing.Size(110, 20);
            this.numTasDepFis.TabIndex = 31;
            // 
            // txtMetDep
            // 
            this.txtMetDep.Location = new System.Drawing.Point(17, 28);
            this.txtMetDep.Name = "txtMetDep";
            this.txtMetDep.Size = new System.Drawing.Size(110, 20);
            this.txtMetDep.TabIndex = 32;
            // 
            // tabPageSeguro
            // 
            this.tabPageSeguro.Controls.Add(this.lblTelefono);
            this.tabPageSeguro.Controls.Add(this.lblCostoMantenimiento);
            this.tabPageSeguro.Controls.Add(this.lblDeducible);
            this.tabPageSeguro.Controls.Add(this.lblUltimoMantenimiento);
            this.tabPageSeguro.Controls.Add(this.lblMontoAsegurado);
            this.tabPageSeguro.Controls.Add(this.lblCompania);
            this.tabPageSeguro.Controls.Add(this.lblResponsable);
            this.tabPageSeguro.Controls.Add(this.lblVigencia);
            this.tabPageSeguro.Controls.Add(this.lblPeriodoMantenimiento);
            this.tabPageSeguro.Controls.Add(this.lblPrimaTotal);
            this.tabPageSeguro.Controls.Add(this.lblAgente);
            this.tabPageSeguro.Controls.Add(this.lblProximoMantenimiento);
            this.tabPageSeguro.Controls.Add(this.lblCobertura);
            this.tabPageSeguro.Controls.Add(this.numCostoMan);
            this.tabPageSeguro.Controls.Add(this.lblPolizaSeguro);
            this.tabPageSeguro.Controls.Add(this.dtUltMan);
            this.tabPageSeguro.Controls.Add(this.numDeducible);
            this.tabPageSeguro.Controls.Add(this.txtResponsable);
            this.tabPageSeguro.Controls.Add(this.numMontoAseg);
            this.tabPageSeguro.Controls.Add(this.dtVigencia);
            this.tabPageSeguro.Controls.Add(this.numPeriodoMan);
            this.tabPageSeguro.Controls.Add(this.txtTelefono);
            this.tabPageSeguro.Controls.Add(this.numPrima);
            this.tabPageSeguro.Controls.Add(this._dtProxMan);
            this.tabPageSeguro.Controls.Add(this.txtCompAseg);
            this.tabPageSeguro.Controls.Add(this.txtCobertura);
            this.tabPageSeguro.Controls.Add(this.txtAgente);
            this.tabPageSeguro.Controls.Add(this.txtPolizaSeg);
            this.tabPageSeguro.Location = new System.Drawing.Point(4, 22);
            this.tabPageSeguro.Name = "tabPageSeguro";
            this.tabPageSeguro.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageSeguro.Size = new System.Drawing.Size(766, 248);
            this.tabPageSeguro.TabIndex = 2;
            this.tabPageSeguro.Text = "Seguro / Mantenimiento";
            this.tabPageSeguro.UseVisualStyleBackColor = true;
            // 
            // lblTelefono
            // 
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Location = new System.Drawing.Point(610, 14);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(52, 13);
            this.lblTelefono.TabIndex = 33;
            this.lblTelefono.Text = "Teléfono:";
            // 
            // lblCostoMantenimiento
            // 
            this.lblCostoMantenimiento.AutoSize = true;
            this.lblCostoMantenimiento.Location = new System.Drawing.Point(402, 103);
            this.lblCostoMantenimiento.Name = "lblCostoMantenimiento";
            this.lblCostoMantenimiento.Size = new System.Drawing.Size(108, 13);
            this.lblCostoMantenimiento.TabIndex = 34;
            this.lblCostoMantenimiento.Text = "Costo mantenimiento:";
            // 
            // lblDeducible
            // 
            this.lblDeducible.AutoSize = true;
            this.lblDeducible.Location = new System.Drawing.Point(402, 56);
            this.lblDeducible.Name = "lblDeducible";
            this.lblDeducible.Size = new System.Drawing.Size(58, 13);
            this.lblDeducible.TabIndex = 34;
            this.lblDeducible.Text = "Deducible:";
            // 
            // lblUltimoMantenimiento
            // 
            this.lblUltimoMantenimiento.AutoSize = true;
            this.lblUltimoMantenimiento.Location = new System.Drawing.Point(167, 103);
            this.lblUltimoMantenimiento.Name = "lblUltimoMantenimiento";
            this.lblUltimoMantenimiento.Size = new System.Drawing.Size(110, 13);
            this.lblUltimoMantenimiento.TabIndex = 34;
            this.lblUltimoMantenimiento.Text = "Último mantenimiento:";
            // 
            // lblMontoAsegurado
            // 
            this.lblMontoAsegurado.AutoSize = true;
            this.lblMontoAsegurado.Location = new System.Drawing.Point(167, 56);
            this.lblMontoAsegurado.Name = "lblMontoAsegurado";
            this.lblMontoAsegurado.Size = new System.Drawing.Size(93, 13);
            this.lblMontoAsegurado.TabIndex = 34;
            this.lblMontoAsegurado.Text = "Monto asegurado:";
            // 
            // lblCompania
            // 
            this.lblCompania.AutoSize = true;
            this.lblCompania.Location = new System.Drawing.Point(167, 14);
            this.lblCompania.Name = "lblCompania";
            this.lblCompania.Size = new System.Drawing.Size(119, 13);
            this.lblCompania.TabIndex = 35;
            this.lblCompania.Text = "Compañia aseguradora:";
            // 
            // lblResponsable
            // 
            this.lblResponsable.AutoSize = true;
            this.lblResponsable.Location = new System.Drawing.Point(518, 102);
            this.lblResponsable.Name = "lblResponsable";
            this.lblResponsable.Size = new System.Drawing.Size(72, 13);
            this.lblResponsable.TabIndex = 36;
            this.lblResponsable.Text = "Responsable:";
            // 
            // lblVigencia
            // 
            this.lblVigencia.AutoSize = true;
            this.lblVigencia.Location = new System.Drawing.Point(518, 56);
            this.lblVigencia.Name = "lblVigencia";
            this.lblVigencia.Size = new System.Drawing.Size(51, 13);
            this.lblVigencia.TabIndex = 36;
            this.lblVigencia.Text = "Vigencia:";
            // 
            // lblPeriodoMantenimiento
            // 
            this.lblPeriodoMantenimiento.AutoSize = true;
            this.lblPeriodoMantenimiento.Location = new System.Drawing.Point(283, 103);
            this.lblPeriodoMantenimiento.Name = "lblPeriodoMantenimiento";
            this.lblPeriodoMantenimiento.Size = new System.Drawing.Size(117, 13);
            this.lblPeriodoMantenimiento.TabIndex = 36;
            this.lblPeriodoMantenimiento.Text = "Periodo mantenimiento:";
            // 
            // lblPrimaTotal
            // 
            this.lblPrimaTotal.AutoSize = true;
            this.lblPrimaTotal.Location = new System.Drawing.Point(283, 56);
            this.lblPrimaTotal.Name = "lblPrimaTotal";
            this.lblPrimaTotal.Size = new System.Drawing.Size(59, 13);
            this.lblPrimaTotal.TabIndex = 36;
            this.lblPrimaTotal.Text = "Prima total:";
            // 
            // lblAgente
            // 
            this.lblAgente.AutoSize = true;
            this.lblAgente.Location = new System.Drawing.Point(375, 14);
            this.lblAgente.Name = "lblAgente";
            this.lblAgente.Size = new System.Drawing.Size(94, 13);
            this.lblAgente.TabIndex = 37;
            this.lblAgente.Text = "Agente de seguro:";
            // 
            // lblProximoMantenimiento
            // 
            this.lblProximoMantenimiento.AutoSize = true;
            this.lblProximoMantenimiento.Location = new System.Drawing.Point(10, 102);
            this.lblProximoMantenimiento.Name = "lblProximoMantenimiento";
            this.lblProximoMantenimiento.Size = new System.Drawing.Size(105, 13);
            this.lblProximoMantenimiento.TabIndex = 38;
            this.lblProximoMantenimiento.Text = "Próx. mantenimiento:";
            // 
            // lblCobertura
            // 
            this.lblCobertura.AutoSize = true;
            this.lblCobertura.Location = new System.Drawing.Point(10, 56);
            this.lblCobertura.Name = "lblCobertura";
            this.lblCobertura.Size = new System.Drawing.Size(94, 13);
            this.lblCobertura.TabIndex = 38;
            this.lblCobertura.Text = "Tipo de cobertura:";
            // 
            // numCostoMan
            // 
            this.numCostoMan.Location = new System.Drawing.Point(402, 119);
            this.numCostoMan.Name = "numCostoMan";
            this.numCostoMan.Size = new System.Drawing.Size(110, 20);
            this.numCostoMan.TabIndex = 41;
            // 
            // lblPolizaSeguro
            // 
            this.lblPolizaSeguro.AutoSize = true;
            this.lblPolizaSeguro.Location = new System.Drawing.Point(10, 14);
            this.lblPolizaSeguro.Name = "lblPolizaSeguro";
            this.lblPolizaSeguro.Size = new System.Drawing.Size(73, 13);
            this.lblPolizaSeguro.TabIndex = 39;
            this.lblPolizaSeguro.Text = "Póliza seguro:";
            // 
            // dtUltMan
            // 
            this.dtUltMan.Location = new System.Drawing.Point(167, 119);
            this.dtUltMan.Name = "dtUltMan";
            this.dtUltMan.Size = new System.Drawing.Size(110, 20);
            this.dtUltMan.TabIndex = 41;
            // 
            // numDeducible
            // 
            this.numDeducible.Location = new System.Drawing.Point(402, 72);
            this.numDeducible.Name = "numDeducible";
            this.numDeducible.Size = new System.Drawing.Size(110, 20);
            this.numDeducible.TabIndex = 41;
            // 
            // txtResponsable
            // 
            this.txtResponsable.Location = new System.Drawing.Point(518, 118);
            this.txtResponsable.Name = "txtResponsable";
            this.txtResponsable.Size = new System.Drawing.Size(232, 20);
            this.txtResponsable.TabIndex = 43;
            // 
            // numMontoAseg
            // 
            this.numMontoAseg.Location = new System.Drawing.Point(167, 72);
            this.numMontoAseg.Name = "numMontoAseg";
            this.numMontoAseg.Size = new System.Drawing.Size(110, 20);
            this.numMontoAseg.TabIndex = 41;
            // 
            // dtVigencia
            // 
            this.dtVigencia.Location = new System.Drawing.Point(518, 72);
            this.dtVigencia.Name = "dtVigencia";
            this.dtVigencia.Size = new System.Drawing.Size(232, 20);
            this.dtVigencia.TabIndex = 43;
            // 
            // numPeriodoMan
            // 
            this.numPeriodoMan.Location = new System.Drawing.Point(283, 119);
            this.numPeriodoMan.Name = "numPeriodoMan";
            this.numPeriodoMan.Size = new System.Drawing.Size(110, 20);
            this.numPeriodoMan.TabIndex = 43;
            // 
            // txtTelefono
            // 
            this.txtTelefono.Location = new System.Drawing.Point(610, 30);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(140, 20);
            this.txtTelefono.TabIndex = 40;
            // 
            // numPrima
            // 
            this.numPrima.Location = new System.Drawing.Point(283, 72);
            this.numPrima.Name = "numPrima";
            this.numPrima.Size = new System.Drawing.Size(110, 20);
            this.numPrima.TabIndex = 43;
            // 
            // _dtProxMan
            // 
            this._dtProxMan.Location = new System.Drawing.Point(10, 118);
            this._dtProxMan.Name = "_dtProxMan";
            this._dtProxMan.Size = new System.Drawing.Size(151, 20);
            this._dtProxMan.TabIndex = 45;
            // 
            // txtCompAseg
            // 
            this.txtCompAseg.Location = new System.Drawing.Point(167, 30);
            this.txtCompAseg.Name = "txtCompAseg";
            this.txtCompAseg.Size = new System.Drawing.Size(202, 20);
            this.txtCompAseg.TabIndex = 42;
            // 
            // txtCobertura
            // 
            this.txtCobertura.Location = new System.Drawing.Point(10, 72);
            this.txtCobertura.Name = "txtCobertura";
            this.txtCobertura.Size = new System.Drawing.Size(151, 20);
            this.txtCobertura.TabIndex = 45;
            // 
            // txtAgente
            // 
            this.txtAgente.Location = new System.Drawing.Point(375, 30);
            this.txtAgente.Name = "txtAgente";
            this.txtAgente.Size = new System.Drawing.Size(229, 20);
            this.txtAgente.TabIndex = 44;
            // 
            // txtPolizaSeg
            // 
            this.txtPolizaSeg.Location = new System.Drawing.Point(10, 30);
            this.txtPolizaSeg.Name = "txtPolizaSeg";
            this.txtPolizaSeg.Size = new System.Drawing.Size(151, 20);
            this.txtPolizaSeg.TabIndex = 46;
            // 
            // lblEjercicio
            // 
            this.lblEjercicio.AutoSize = true;
            this.lblEjercicio.Location = new System.Drawing.Point(15, 15);
            this.lblEjercicio.Name = "lblEjercicio";
            this.lblEjercicio.Size = new System.Drawing.Size(50, 13);
            this.lblEjercicio.TabIndex = 22;
            this.lblEjercicio.Text = "Ejercicio:";
            // 
            // cmbEjercicio
            // 
            this.cmbEjercicio.Location = new System.Drawing.Point(71, 11);
            this.cmbEjercicio.Name = "cmbEjercicio";
            this.cmbEjercicio.Size = new System.Drawing.Size(107, 21);
            this.cmbEjercicio.TabIndex = 36;
            // 
            // ActivoFijoCatalogoForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 530);
            this.Controls.Add(this.cmbEjercicio);
            this.Controls.Add(this.tabControls);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnNuevo);
            this.Controls.Add(this.gridData);
            this.Controls.Add(this.txtBuscar);
            this.Controls.Add(this.lblEjercicio);
            this.Controls.Add(this.lblBuscar);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ActivoFijoCatalogoForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Catálogo de activos fijos";
            ((System.ComponentModel.ISupportInitialize)(this.gridData)).EndInit();
            this.tabControls.ResumeLayout(false);
            this.tabPageGeneral.ResumeLayout(false);
            this.tabPageGeneral.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTipoCambio)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numVida)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMontoOrigEx)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numValMer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMontoOrig)).EndInit();
            this.tabPageDepreciacion.ResumeLayout(false);
            this.tabPageDepreciacion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDepFis)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDepAcu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxDed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTasDep)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTasDepFis)).EndInit();
            this.tabPageSeguro.ResumeLayout(false);
            this.tabPageSeguro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCostoMan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDeducible)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMontoAseg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPeriodoMan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrima)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView gridData;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.TabControl tabControls;
        private System.Windows.Forms.TabPage tabPageGeneral;
        private System.Windows.Forms.TabPage tabPageDepreciacion;
        private System.Windows.Forms.TabPage tabPageSeguro;
        private System.Windows.Forms.Label lblTipoCambio;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblVidaUtil;
        private System.Windows.Forms.Label lblFechaAdquisicion;
        private System.Windows.Forms.Label lblLocalizacion;
        private System.Windows.Forms.Label lblMontoOriginalExt;
        private System.Windows.Forms.Label lblDepartamento;
        private System.Windows.Forms.Label lblTipoDeActivo;
        private System.Windows.Forms.Label lblValorMercado;
        private System.Windows.Forms.Label lblBandInm;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.Label lblObservaciones;
        private System.Windows.Forms.Label lblMontoOriginal;
        private System.Windows.Forms.Label lblSerie;
        private System.Windows.Forms.NumericUpDown numTipoCambio;
        private System.Windows.Forms.NumericUpDown numVida;
        private System.Windows.Forms.Label lblPrefijo;
        private System.Windows.Forms.DateTimePicker dtFechaAdq;
        private System.Windows.Forms.NumericUpDown numMontoOrigEx;
        private System.Windows.Forms.TextBox txtStatus;
        private System.Windows.Forms.ComboBox numDepto;
        private System.Windows.Forms.NumericUpDown numValMer;
        private System.Windows.Forms.TextBox txtLocaliz;
        private System.Windows.Forms.TextBox txtObserv;
        private System.Windows.Forms.TextBox txtBand;
        private System.Windows.Forms.NumericUpDown numMontoOrig;
        private System.Windows.Forms.ComboBox cmbTipo;
        private System.Windows.Forms.TextBox txtSerie;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.TextBox txtClave;
        private System.Windows.Forms.Label lblAcumuladaFiscal;
        private System.Windows.Forms.Label lblDepresiacionAcumulada;
        private System.Windows.Forms.Label lblMaxDeduccion;
        private System.Windows.Forms.Label lblInicioDepFiscal;
        private System.Windows.Forms.Label lblTasaDep;
        private System.Windows.Forms.Label lblFechaEliminacion;
        private System.Windows.Forms.Label lblTasaDepFiscal;
        private System.Windows.Forms.Label lblInicioDep;
        private System.Windows.Forms.Label lblMetodo;
        private System.Windows.Forms.NumericUpDown numDepFis;
        private System.Windows.Forms.NumericUpDown numDepAcu;
        private System.Windows.Forms.DateTimePicker dtIniDepFis;
        private System.Windows.Forms.NumericUpDown numMaxDed;
        private System.Windows.Forms.DateTimePicker dtFechaEliminacion;
        private System.Windows.Forms.NumericUpDown numTasDep;
        private System.Windows.Forms.DateTimePicker dtIniDep;
        private System.Windows.Forms.NumericUpDown numTasDepFis;
        private System.Windows.Forms.TextBox txtMetDep;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.Label lblCostoMantenimiento;
        private System.Windows.Forms.Label lblDeducible;
        private System.Windows.Forms.Label lblUltimoMantenimiento;
        private System.Windows.Forms.Label lblMontoAsegurado;
        private System.Windows.Forms.Label lblCompania;
        private System.Windows.Forms.Label lblResponsable;
        private System.Windows.Forms.Label lblVigencia;
        private System.Windows.Forms.Label lblPeriodoMantenimiento;
        private System.Windows.Forms.Label lblPrimaTotal;
        private System.Windows.Forms.Label lblAgente;
        private System.Windows.Forms.Label lblProximoMantenimiento;
        private System.Windows.Forms.Label lblCobertura;
        private System.Windows.Forms.NumericUpDown numCostoMan;
        private System.Windows.Forms.Label lblPolizaSeguro;
        private System.Windows.Forms.DateTimePicker dtUltMan;
        private System.Windows.Forms.NumericUpDown numDeducible;
        private System.Windows.Forms.TextBox txtResponsable;
        private System.Windows.Forms.NumericUpDown numMontoAseg;
        private System.Windows.Forms.DateTimePicker dtVigencia;
        private System.Windows.Forms.NumericUpDown numPeriodoMan;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.NumericUpDown numPrima;
        private System.Windows.Forms.DateTimePicker _dtProxMan;
        private System.Windows.Forms.TextBox txtCompAseg;
        private System.Windows.Forms.TextBox txtCobertura;
        private System.Windows.Forms.TextBox txtAgente;
        private System.Windows.Forms.TextBox txtPolizaSeg;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.TextBox txtMarca;
        private System.Windows.Forms.Label lblEjercicio;
        private System.Windows.Forms.ComboBox cmbEjercicio;
        private System.Windows.Forms.DataGridViewTextBoxColumn Clave;
        private System.Windows.Forms.DataGridViewComboBoxColumn Tipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Descripcion;
        private System.Windows.Forms.DataGridViewTextBoxColumn MontoOriginal;
        private System.Windows.Forms.DataGridViewTextBoxColumn FecAdquisicion;
        private System.Windows.Forms.DataGridViewTextBoxColumn Status;
        private System.Windows.Forms.DataGridViewTextBoxColumn NumSerie;
        private System.Windows.Forms.DataGridViewTextBoxColumn TipoCambio;
    }
}