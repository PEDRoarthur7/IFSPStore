using IFSPStore.App.Base;
using IFSPStore.App.ViewModel;
using IFSPStore.Domain.Base;
using IFSPStore.Domain.Entities;
using IFSPStore.Service.Validators;
using System.Xml.Linq;

namespace IFSPStore.App.Register
{
    public partial class UserForm : BaseForm
    {
        private IBaseService<User> _userService;
        private List<UserViewModel>? users;
        public static bool loginUser;

        public UserForm(IBaseService<User> userService)
        {
            _userService = userService;
            InitializeComponent();

            // --- ADICIONEI ESTA LINHA ---
            // Isso avisa o grid para usar a formatação especial
            dataGridViewList.CellFormatting += DataGridViewList_CellFormatting;
        }

        private void FormToObject(User user)
        {
            user.Name = txtName.Text;
            user.Login = txtLogin.Text;
            user.Email = txtEmail.Text;
            user.Password = txtPassword.Text;
            user.RegisterDate = DateTime.Now;
            user.IsActive = true;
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
                        MessageBox.Show("ID do usuário inválido para edição. Selecione um registro na lista.",
                                "Erro de Edição", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var user = _userService.GetById<User>(id);

                    if (user == null)
                    {
                        MessageBox.Show($"Usuário com ID {id} não encontrado no banco de dados. O registro pode ter sido excluído.",
                                "Erro de Edição", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    FormToObject(user);
                    user = _userService.Update<User, User, UserValidator>(user);

                    PopulateGrid();
                }
                else
                {
                    var user = new User();
                    FormToObject(user);
                    _userService.Add<User, User, UserValidator>(user);

                    if (loginUser)
                    {
                        MainForm.user = user;
                        loginUser = false;
                        DialogResult = DialogResult.OK;
                        Close();
                    }
                    else
                    {
                        PopulateGrid();
                    }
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
                var confirmResult = MessageBox.Show($"Tem certeza que deseja excluir o Usuário ID: {id}?",
                                 "Confirmação de Exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmResult == DialogResult.Yes)
                {
                    _userService.Delete(id);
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
            users = _userService.Get<UserViewModel>().ToList();
            dataGridViewList.DataSource = users;
            dataGridViewList.Columns["Name"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        protected override void GridToForm(DataGridViewRow? record)
        {
            if (record == null)
            {
                txtId.Text = string.Empty;
                txtName.Text = string.Empty;
                txtLogin.Text = string.Empty;
                txtEmail.Text = string.Empty;
                txtPassword.Text = string.Empty;
                return;
            }

            if (record.Cells["Id"].Value != null)
            {
                txtId.Text = record.Cells["Id"].Value.ToString();
            }

            txtName.Text = record.Cells["Name"].Value.ToString();
            txtLogin.Text = record.Cells["Login"].Value.ToString();
            txtEmail.Text = record.Cells["Email"].Value.ToString();
            txtPassword.Text = record.Cells["Password"].Value.ToString();
        }

        private void tabPageList_Click(object sender, EventArgs e)
        {

        }

        private void DataGridViewList_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex >= 0 && dataGridViewList.Columns[e.ColumnIndex].Name == "Password" && e.Value != null)
            {
               
                e.Value = new string('*', e.Value.ToString().Length);
            }
        }
    }
}