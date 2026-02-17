private bool ValidateInput()
{
    if (string.IsNullOrWhiteSpace(txtProductID.Text) ||
        string.IsNullOrWhiteSpace(txtProductName.Text))
    {
        MessageBox.Show("กรุณากรอกข้อมูลให้ครบ");
        return false;
    }

    if (!decimal.TryParse(txtUnitPrice.Text, out _) ||
        !int.TryParse(txtQuantity.Text, out _))
    {
        MessageBox.Show("ราคากับจำนวนต้องเป็นตัวเลข");
        return false;
    }

    return true;
}
