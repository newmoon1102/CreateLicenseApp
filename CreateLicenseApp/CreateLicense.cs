using System;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace CreateLicenseApp
{
    public partial class frmCreateLicense : Form
    {
        private string key = "";
        private string imagePath = "";

        public frmCreateLicense()
        {
            InitializeComponent();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                key = "";
                txtLicense.Text = "";

                if (txtUUID.Text == "")
                {
                    MessageBox.Show("Vui lòng nhập mã UUID.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else
                {
                    if (txtUUID.Text.Trim().Length != 32)
                    {
                        MessageBox.Show("Mã UUID không đúng.Vui lòng kiểm tra lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                key = txtUUID.Text.Trim();

                if (cbbKeyType.Text == "Chọn mã kích hoạt")
                {
                    MessageBox.Show("Vui lòng chọn mã kích hoạt.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cbbKeyType.Text == "Quyền truy cập tất cả")
                {
                    key = "PEVCSALL" + key.Substring(16, 16) + key.Substring(0, 16) + "ALL05";
                }
                else if (cbbKeyType.Text == "Mã toàn khóa học")
                {
                    if (txtCourseID.Text == "")
                    {
                        MessageBox.Show("Vui lòng nhập mã sản phẩm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (txtCourseID.Text.Length != 3)
                    {
                        MessageBox.Show("Mã sản phẩm không đúng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    key = "PEVCS" + txtCourseID.Text.Trim() + key + "ALL05";
                }
                else if (cbbKeyType.Text == "Mã từng khóa học")
                {
                    if (txtCourseID.Text == "")
                    {
                        MessageBox.Show("Vui lòng nhập mã sản phẩm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (txtCourseID.Text.Length != 8)
                    {
                        MessageBox.Show("Mã sản phẩm không đúng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    key = txtCourseID.Text.Trim() + key + "LMT05";
                }
                else if (cbbKeyType.Text == "Mã dùng thử")
                {
                    if (txtCourseID.Text == "")
                    {
                        MessageBox.Show("Vui lòng nhập mã sản phẩm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (txtCourseID.Text.Length != 3 && txtCourseID.Text.Length != 8)
                    {
                        MessageBox.Show("Mã sản phẩm không đúng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (txtTrialNum.Text == "")
                    {
                        MessageBox.Show("Vui lòng nhập số ngày dùng thử (0-99).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    else
                    {
                        if (Regex.IsMatch(txtTrialNum.Text, "[^0-9]"))
                        {
                            MessageBox.Show("Vui lòng nhập số ngày dùng thử (0-99).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string subKey = null;
                    if (txtCourseID.Text.Length == 3)
                    {
                        subKey = "PEVCS" + txtCourseID.Text.Trim();
                    }
                    else
                    {
                        subKey = txtCourseID.Text.Trim();
                    }

                    key = subKey + key + "TRL" + txtTrialNum.Text.PadLeft(2, '0');
                }

                string license = VDCSDK.App.EncryptKey(key, true);
                txtLicense.Text = license;
            }
            catch
            {
                MessageBox.Show("Xảy ra lỗi trong quá trình tạo mã.Vui lòng kiểm tra và thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLicense.Text = "";
                return;
            }
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            if(txtLicense.Text == "")
            {
                MessageBox.Show("Vui lòng tạo mã kích hoạt.","Lỗi",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }
            txtLicense.SelectAll();
            txtLicense.Focus();
            SendKeys.SendWait("^(c)");
        }

        private void frmCreateLicense_Load(object sender, EventArgs e)
        {
            cbbKeyType.Text = "Chọn mã kích hoạt";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtLicense.Text == "")
            {
                MessageBox.Show("Vui lòng tạo mã kích hoạt.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DialogResult result = fbDialog.ShowDialog();
                if (result == DialogResult.OK)
                {
                    WriteLicenseFiles(fbDialog.SelectedPath);
                    MessageBox.Show("Mã khóa học đã lưu thành công.", "Hoàn thành", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch
            {
                MessageBox.Show("Lưu mã thất bại. Vui lòng thử lại sau.","Lỗi",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        // Ghi license.txt (toàn bộ thông tin) và ảnh đính kèm vào thư mục chỉ định
        private void WriteLicenseFiles(string folder)
        {
            string output = Path.Combine(folder, "license.txt");
            using (var stream = File.CreateText(output))
            {
                stream.WriteLine(string.Format("{0}: {1}", "Mã yêu cầu", txtRequest.Text));
                stream.WriteLine(string.Format("{0}: {1}", "Mã UUID", txtUUID.Text));
                if (txtCourseID.Text != "")
                {
                    stream.WriteLine(string.Format("{0}: {1}", "Mã sản phẩm", txtCourseID.Text));
                }
                stream.WriteLine(string.Format("{0}: {1}", "Loại Key", cbbKeyType.Text));
                if (cbbKeyType.Text == "Mã dùng thử")
                {
                    stream.WriteLine(string.Format("{0}: {1}", "Số ngày dùng thử", txtTrialNum.Text));
                }
                stream.WriteLine(string.Format("{0}: {1}", "Mã kích hoạt", txtLicense.Text));
                if (txtExtra.Text.Trim() != "")
                {
                    stream.WriteLine(string.Format("{0}: {1}", "Thông tin thêm", txtExtra.Text.Trim()));
                }
                if (imagePath != "" && File.Exists(imagePath))
                {
                    string imageName = "license_image" + Path.GetExtension(imagePath).ToLower();
                    File.Copy(imagePath, Path.Combine(folder, imageName), true);
                    stream.WriteLine(string.Format("{0}: {1}", "Hình ảnh đính kèm", imageName));
                }
            }
        }

        // Tìm thư mục iCloud Drive (cài iCloud for Windows)
        private static string FindICloudDrive()
        {
            string profile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            string[] candidates = new string[]
            {
                Path.Combine(profile, "iCloudDrive"),
                Path.Combine(profile, "iCloud Drive"),
                Path.Combine(profile, @"Library\Mobile Documents\com~apple~CloudDocs")
            };
            foreach (string c in candidates)
            {
                if (Directory.Exists(c))
                {
                    return c;
                }
            }
            return null;
        }

        private void btnSync_Click(object sender, EventArgs e)
        {
            if (txtLicense.Text == "")
            {
                MessageBox.Show("Vui lòng tạo mã kích hoạt.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string icloud = FindICloudDrive();
            if (icloud == null)
            {
                MessageBox.Show("Không tìm thấy thư mục iCloud Drive.\nVui lòng cài iCloud for Windows, đăng nhập và bật iCloud Drive.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string name = txtRequest.Text.Trim();
                foreach (char c in Path.GetInvalidFileNameChars())
                {
                    name = name.Replace(c, '_');
                }
                if (name == "")
                {
                    name = txtUUID.Text.Trim();
                }
                string folder = Path.Combine(Path.Combine(icloud, "CreateLicenseApp"), name + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"));
                Directory.CreateDirectory(folder);
                WriteLicenseFiles(folder);
                MessageBox.Show("Đã lưu vào iCloud Drive:\n" + folder + "\niCloud sẽ tự đồng bộ lên cloud.", "Hoàn thành", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show("Đồng bộ iCloud thất bại. Vui lòng thử lại sau.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAttach_Click(object sender, EventArgs e)
        {
            if (dlgImage.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                // Đọc vào bộ nhớ để không khóa file gốc
                using (var src = new Bitmap(dlgImage.FileName))
                {
                    var bmp = new Bitmap(src);
                    ClearImage();
                    picExtra.Image = bmp;
                }
                imagePath = dlgImage.FileName;
            }
            catch
            {
                MessageBox.Show("Không thể mở hình ảnh. Vui lòng chọn file ảnh hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRemoveImage_Click(object sender, EventArgs e)
        {
            ClearImage();
        }

        private void ClearImage()
        {
            if (picExtra.Image != null)
            {
                picExtra.Image.Dispose();
                picExtra.Image = null;
            }
            imagePath = "";
        }
    }
}
