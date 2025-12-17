using IFSPStore.App.Base;
using IFSPStore.App.ViewModel;
using IFSPStore.Domain.Base;
using IFSPStore.Domain.Entities;
using IFSPStore.Service.Validators;
using MySqlX.XDevAPI;
using System.Xml.Linq;

namespace IFSPStore.App.Register
{
    public partial class CustomerForm : BaseForm
    {
        private IBaseService<Customer> _customerService;
        private IBaseService<City> _cityService;
        private List<CustomerViewModel>? customers;

        public CustomerForm(IBaseService<Customer> customerService, IBaseService<City> cityService)
        {
            _customerService = customerService;
            _cityService = cityService;
            InitializeComponent();
            LoadCities();
        }

        private void LoadCities()
        {
            txtCity.ValueMember = "Id";
            txtCity.DisplayMember = "NameState";
            txtCity.DataSource = _cityService.Get<CityViewModel>().ToList();
        }

        private void FormToObject(Customer customer)
        {
            customer.Name = txtName.Text;
            customer.Address = txtAddress.Text;
            customer.Document = txtDocument.Text;
            customer.District = txtDistrict.Text;

            
            var selectedValue = txtCity.SelectedValue?.ToString() ?? string.Empty;

            if (int.TryParse(selectedValue, out var idGroup))
            {
                var city = _cityService.GetById<City>(idGroup);

               
                if (city == null)
                {
                    
                    MessageBox.Show("A cidade selecionada não foi encontrada.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    customer.City = city;
                }
            }
            
        }

        protected override void Save()
        {
            try
            {
                if (IsEditMode)
                {
                    int.TryParse(txtId.Text, out int id);

                    
                    if (id <= 0)
                    {
                        MessageBox.Show("ID do cliente inválido para edição.", "Erro de Edição", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var customer = _customerService.GetById<Customer>(id);

                    
                    if (customer == null)
                    {
                        MessageBox.Show($"Cliente com ID {id} não encontrado. O registro pode ter sido excluído.",
                                        "Erro de Edição", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    FormToObject(customer);
                    customer = _customerService.Update<Customer, Customer, CustomerValidator>(customer);

                    PopulateGrid(); 
                }
                else
                {
                    var customer = new Customer();
                    FormToObject(customer);
                    _customerService.Add<Customer, Customer, CustomerValidator>(customer);

                    PopulateGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                                @"IFSP Store", MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        protected override void Delete(int id)
        {
            try
            {
                var confirmResult = MessageBox.Show($"Tem certeza que deseja excluir o Cliente ID: {id}?",
                                                   "Confirmação de Exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmResult == DialogResult.Yes)
                {
                    _customerService.Delete(id);
                    PopulateGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                                @"IFSP Store", MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        protected override void PopulateGrid()
        {
            customers = _customerService.Get<CustomerViewModel>().ToList();
            dataGridViewList.DataSource = customers;
            dataGridViewList.Columns["Name"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewList.Columns["IdCity"]!.Visible = false;
        }

        protected override void GridToForm(DataGridViewRow? record)
        {
          
            if (record == null) return;

           

            if (record.Cells["Id"].Value != null)
            {
                txtId.Text = record.Cells["Id"].Value.ToString();
            }

          
            if (record.Cells["Name"].Value != null)
            {
                txtName.Text = record.Cells["Name"].Value.ToString();
            }

         
            txtAddress.Text = record.Cells["Address"].Value?.ToString() ?? string.Empty;
            txtDocument.Text = record.Cells["Document"].Value?.ToString() ?? string.Empty;
            txtDistrict.Text = record.Cells["District"].Value?.ToString() ?? string.Empty;

          
            if (record.Cells["IdCity"].Value != null)
            {
                txtCity.SelectedValue = record.Cells["IdCity"].Value;
            }
            else
            {
                txtCity.SelectedValue = null;
            }
        }
    }
}