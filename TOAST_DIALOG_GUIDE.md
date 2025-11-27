# 📋 Hướng dẫn sử dụng Toast Notifications và Confirm Dialog

## 📌 Tổng quan

Hệ thống đã được nâng cấp để sử dụng:

- **Blazored.Toast** - Hiển thị thông báo toast hiện đại
- **ConfirmDialog** - Component xác nhận hành động tùy chỉnh

Thay thế hoàn toàn JavaScript `alert()` và `confirm()`.

---

## 🍞 Toast Notifications

### 1. Setup trong component

```razor
@inject IToastService ToastService
```

### 2. Các loại Toast

#### ✅ Success (Thành công)

```csharp
ToastService.ShowSuccess("Thêm danh mục thành công");
ToastService.ShowSuccess("Cập nhật thông tin thành công");
```

#### ❌ Error (Lỗi)

```csharp
ToastService.ShowError("Có lỗi xảy ra");
ToastService.ShowError($"Lỗi: {ex.Message}");
```

#### ℹ️ Info (Thông tin)

```csharp
ToastService.ShowInfo("Đang xử lý yêu cầu của bạn");
ToastService.ShowInfo("Có 3 mục mới được cập nhật");
```

#### ⚠️ Warning (Cảnh báo)

```csharp
ToastService.ShowWarning("Dữ liệu sắp hết hạn");
ToastService.ShowWarning("Vui lòng kiểm tra thông tin");
```

### 3. Ví dụ thực tế

#### Trong CRUD operations:

```csharp
private async Task HandleSubmit() {
    isSubmitting = true;
    try {
        if (isEditMode) {
            await CategoryService.UpdateCategory(editingCategory.Id, editingCategory.CategoryName);
            ToastService.ShowSuccess("Cập nhật danh mục thành công");
        }
        else {
            await CategoryService.CreateCategory(editingCategory.CategoryName);
            ToastService.ShowSuccess("Thêm danh mục thành công");
        }
        isDialogOpen = false;
        await LoadData();
    }
    catch (Exception ex) {
        ToastService.ShowError($"Lỗi: {ex.Message}");
    }
    finally {
        isSubmitting = false;
    }
}
```

#### Trong Login:

```csharp
private async Task HandleLogin() {
    isLoading = true;
    try {
        await AuthService.Login(loginModel);
        ToastService.ShowSuccess("Đăng nhập thành công");
        Navigation.NavigateTo("/dashboard");
    }
    catch (Exception ex) {
        ToastService.ShowError(ex.Message);
    }
    finally {
        isLoading = false;
    }
}
```

---

## 💬 Confirm Dialog

### 1. Thêm component vào markup

```razor
<ConfirmDialog @bind-IsOpen="isConfirmDeleteOpen"
               Title="Xóa danh mục"
               Message="@($"Bạn có chắc chắn muốn xóa danh mục {deletingCategory?.CategoryName}?")"
               ConfirmText="Xóa"
               CancelText="Hủy"
               OnConfirm="ConfirmDelete"
               IsProcessing="isDeleting" />
```

### 2. Khai báo biến state trong @code

```csharp
private bool isConfirmDeleteOpen;
private CategoryDto? deletingCategory;
private bool isDeleting;
```

### 3. Mở dialog khi user click xóa

```csharp
private void DeleteCategory(CategoryDto category) {
    deletingCategory = category;
    isConfirmDeleteOpen = true;
}
```

### 4. Xử lý khi user xác nhận

```csharp
private async Task ConfirmDelete() {
    if (deletingCategory == null) return;

    isDeleting = true;
    try {
        await CategoryService.DeleteCategory(deletingCategory.Id);
        ToastService.ShowSuccess($"Xóa danh mục {deletingCategory.CategoryName} thành công");
        isConfirmDeleteOpen = false;
        await LoadData();
    }
    catch (Exception ex) {
        ToastService.ShowError($"Lỗi: {ex.Message}");
    }
    finally {
        isDeleting = false;
        deletingCategory = null;
    }
}
```

### 5. Props của ConfirmDialog

| Prop           | Type            | Mặc định   | Mô tả                      |
| -------------- | --------------- | ---------- | -------------------------- |
| `IsOpen`       | `bool`          | -          | Trạng thái hiển thị dialog |
| `Title`        | `string`        | "Xác nhận" | Tiêu đề dialog             |
| `Message`      | `string`        | -          | Nội dung thông báo         |
| `ConfirmText`  | `string`        | "Xác nhận" | Text nút xác nhận          |
| `CancelText`   | `string`        | "Hủy"      | Text nút hủy               |
| `OnConfirm`    | `EventCallback` | -          | Callback khi xác nhận      |
| `IsProcessing` | `bool`          | `false`    | Hiển thị loading khi xử lý |

---

## 📝 Ví dụ hoàn chỉnh

### Example 1: CRUD Danh mục

```razor
@page "/categories"
@inject ICategoryService CategoryService
@inject IToastService ToastService

<div class="p-6">
    <Button OnClick="OpenAddDialog">Thêm mới</Button>

    <table>
        @foreach (var item in categories) {
            <tr>
                <td>@item.CategoryName</td>
                <td>
                    <Button OnClick="() => OpenEditDialog(item)">Sửa</Button>
                    <Button OnClick="() => DeleteCategory(item)">Xóa</Button>
                </td>
            </tr>
        }
    </table>

    <!-- Dialog thêm/sửa -->
    <Dialog @bind-IsOpen="isDialogOpen">
        <EditForm Model="editingCategory" OnValidSubmit="HandleSubmit">
            <Input @bind-Value="editingCategory.CategoryName"/>
            <Button Type="submit" IsLoading="isSubmitting">Lưu</Button>
        </EditForm>
    </Dialog>

    <!-- Confirm dialog xóa -->
    <ConfirmDialog @bind-IsOpen="isConfirmDeleteOpen"
                   Title="Xóa danh mục"
                   Message="@($"Bạn có chắc chắn muốn xóa {deletingCategory?.CategoryName}?")"
                   ConfirmText="Xóa"
                   OnConfirm="ConfirmDelete"
                   IsProcessing="isDeleting" />
</div>

@code {
    private List<CategoryDto> categories = new();
    private bool isDialogOpen, isEditMode, isSubmitting;
    private CategoryDto editingCategory = new();

    // Confirm dialog state
    private bool isConfirmDeleteOpen;
    private CategoryDto? deletingCategory;
    private bool isDeleting;

    protected override async Task OnInitializedAsync() {
        await LoadData();
    }

    private async Task LoadData() {
        var result = await CategoryService.GetCategories();
        categories = result.Data ?? new();
    }

    private void OpenAddDialog() {
        editingCategory = new CategoryDto();
        isEditMode = false;
        isDialogOpen = true;
    }

    private void OpenEditDialog(CategoryDto category) {
        editingCategory = new() {
            Id = category.Id,
            CategoryName = category.CategoryName
        };
        isEditMode = true;
        isDialogOpen = true;
    }

    private async Task HandleSubmit() {
        isSubmitting = true;
        try {
            if (isEditMode) {
                await CategoryService.UpdateCategory(editingCategory.Id, editingCategory.CategoryName);
                ToastService.ShowSuccess("Cập nhật danh mục thành công");
            }
            else {
                await CategoryService.CreateCategory(editingCategory.CategoryName);
                ToastService.ShowSuccess("Thêm danh mục thành công");
            }
            isDialogOpen = false;
            await LoadData();
        }
        catch (Exception ex) {
            ToastService.ShowError($"Lỗi: {ex.Message}");
        }
        finally {
            isSubmitting = false;
        }
    }

    // Mở confirm dialog
    private void DeleteCategory(CategoryDto category) {
        deletingCategory = category;
        isConfirmDeleteOpen = true;
    }

    // Xử lý xác nhận xóa
    private async Task ConfirmDelete() {
        if (deletingCategory == null) return;

        isDeleting = true;
        try {
            await CategoryService.DeleteCategory(deletingCategory.Id);
            ToastService.ShowSuccess($"Xóa {deletingCategory.CategoryName} thành công");
            isConfirmDeleteOpen = false;
            await LoadData();
        }
        catch (Exception ex) {
            ToastService.ShowError($"Lỗi: {ex.Message}");
        }
        finally {
            isDeleting = false;
            deletingCategory = null;
        }
    }
}
```

### Example 2: Xác nhận hành động Order

```csharp
// Đánh dấu đơn hàng đã thanh toán
private void MarkPaid(OrderDto order) {
    processingOrder = order;
    isConfirmPaidOpen = true;
}

private async Task ConfirmMarkPaid() {
    if (processingOrder == null) return;

    isMarkingPaid = true;
    try {
        await OrderService.MarkAsPaid(processingOrder.Id);
        ToastService.ShowSuccess("Đã xác nhận đơn hàng thanh toán thành công");
        isConfirmPaidOpen = false;
        await LoadData();
    }
    catch (Exception ex) {
        ToastService.ShowError($"Lỗi: {ex.Message}");
    }
    finally {
        isMarkingPaid = false;
        processingOrder = null;
    }
}
```

---

## 🎨 Tùy chỉnh

### Thay đổi vị trí Toast

Trong `App.razor`:

```razor
<BlazoredToasts Position="ToastPosition.TopRight"
                Timeout="5" />
```

Các vị trí khả dụng:

- `TopRight` (mặc định)
- `TopLeft`
- `TopCenter`
- `BottomRight`
- `BottomLeft`
- `BottomCenter`

### Thay đổi thời gian hiển thị

```razor
<BlazoredToasts Timeout="10" /> <!-- 10 giây -->
```

### Custom CSS cho Toast

File `Styles/app.css` đã có sẵn các class:

- `.toast-success` - Toast thành công (viền xanh)
- `.toast-error` - Toast lỗi (viền đỏ)
- `.toast-info` - Toast thông tin (viền xanh dương)
- `.toast-warning` - Toast cảnh báo (viền vàng)

---

## ✅ Best Practices

### 1. Khi nào dùng Toast?

✅ Thông báo kết quả thành công/lỗi sau thao tác  
✅ Thông tin không cần tương tác người dùng  
✅ Feedback nhanh cho người dùng

❌ Thông báo dài, phức tạp  
❌ Thông tin quan trọng cần người dùng đọc kỹ

### 2. Khi nào dùng ConfirmDialog?

✅ Xác nhận trước khi xóa dữ liệu  
✅ Xác nhận hành động quan trọng không thể hoàn tác  
✅ Các quyết định cần sự chọn lựa của người dùng

❌ Hành động đơn giản, có thể hoàn tác  
❌ Thao tác không quan trọng

### 3. Message hay Error message?

**Nên:**

```csharp
ToastService.ShowError($"Lỗi: {ex.Message}");
ToastService.ShowSuccess("Xóa thành công");
```

**Không nên:**

```csharp
ToastService.ShowError("Có lỗi"); // Quá chung chung
ToastService.ShowSuccess("OK"); // Không rõ ràng
```

### 4. Xử lý lỗi đầy đủ

```csharp
try {
    await Service.DoSomething();
    ToastService.ShowSuccess("Thành công");
    // Đóng dialog và refresh data
    isDialogOpen = false;
    await LoadData();
}
catch (Exception ex) {
    ToastService.ShowError($"Lỗi: {ex.Message}");
    // Không đóng dialog để user có thể sửa
}
finally {
    isLoading = false;
}
```

---

## 🔧 Troubleshooting

### Toast không hiển thị?

1. Kiểm tra `IToastService` đã được inject:

```razor
@inject IToastService ToastService
```

2. Kiểm tra `<BlazoredToasts />` có trong `App.razor`

3. Kiểm tra service đã được đăng ký trong `Program.cs`:

```csharp
builder.Services.AddBlazoredToast();
```

4. Hard refresh browser: **Ctrl+Shift+R**

### ConfirmDialog không hoạt động?

1. Kiểm tra `@bind-IsOpen` đúng biến state

2. Kiểm tra `OnConfirm` có callback function

3. Kiểm tra component đã được import (thường tự động)

---

## 📦 Files liên quan

- `Program.cs` - Đăng ký service
- `App.razor` - BlazoredToasts component
- `_Imports.razor` - Import namespaces
- `Styles/app.css` - Custom CSS
- `Components/UI/ConfirmDialog.razor` - Confirm dialog component

---

## 🎯 Checklist

Khi implement Toast và Dialog cho page mới:

- [ ] Inject `IToastService`
- [ ] Thêm toast success cho thêm/sửa thành công
- [ ] Thêm toast error trong catch block
- [ ] Thêm `ConfirmDialog` component vào markup
- [ ] Khai báo state variables (isConfirmOpen, deletingItem, isDeleting)
- [ ] Implement hàm mở dialog (DeleteItem)
- [ ] Implement hàm xác nhận (ConfirmDelete)
- [ ] Reset state sau khi xong (deletingItem = null)
- [ ] Test trên browser

---

## 📚 Tham khảo

- [Blazored.Toast Documentation](https://github.com/Blazored/Toast)
- Các page đã implement: Categories, Customers, Suppliers, Products, Users, Orders, Login
- Component: `Components/UI/ConfirmDialog.razor`

---

**Cập nhật lần cuối:** 27/11/2025
