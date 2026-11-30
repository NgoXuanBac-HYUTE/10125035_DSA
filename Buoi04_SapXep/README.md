# Xác định input/output
---
Input: Một mảng số nguyên nums chưa được sắp xếp
Output: Mảng nums sau khi đã được sắp xếp theo thứ tự tăng dần
Ví dụ: nums = [5, 1, 1, 2, 0, 0]      Kết quả: [0, 0, 1, 1, 2, 5]




# Xác định giải thuật
Giải thuật sử dụng: Merge Sort (Sắp xếp trộn), độ phức tạp thời gian O(n log n) nên đáp ứng tốt giới hạn $50.000$ phần tử của đề bài mà không bị quá thời gian chạy.   






# Viết mã giả
Hàm MergeSort(mảng A, left, right):
    Nếu left >= right thì dừng lại

    mid = (left + right) / 2
    MergeSort(A, left, mid)        // Sắp xếp nửa bên trái
    MergeSort(A, mid + 1, right)   // Sắp xếp nửa bên phải
    Merge(A, left, mid, right)     // Trộn hai nửa lại với nhau

Hàm Merge(mảng A, left, mid, right):
    Tạo mảng tạm temp
    i = left, j = mid + 1

    Trong khi i <= mid và j <= right:
        Nếu A[i] <= A[j]:
            Đưa A[i] vào temp, tăng i
        Ngược lại:
            Đưa A[j] vào temp, tăng j

    Đưa các phần tử còn dư ở nửa trái (nếu có) vào temp
    Đưa các phần tử còn dư ở nửa phải (nếu có) vào temp
    Chép dữ liệu từ temp đè lại vào mảng A từ vị trí left đến right





# Viết demo cho 1 array ít nhất 5 phần tử
Cho mảng ban đầu: [5, 1, 1, 2, 0, 0]   
Bước 1 (Chia đôi mảng):
Tách thành 2 nửa: [5, 1, 1] và [2, 0, 0]
Tiếp tục tách nhỏ thành các mảng 1 phần tử: [5], [1], [1], [2], [0], [0]
Bước 2 (Trộn dần các mảng con theo thứ tự tăng dần):
Trộn [5] và [1] -> [1, 5]. Sau đó trộn tiếp với [1] -> [1, 1, 5]
Trộn [2] và [0] -> [0, 2]. Sau đó trộn tiếp với [0] -> [0, 0, 2]
Bước 3 (Trộn 2 nửa cuối cùng):
Trộn [1, 1, 5] và [0, 0, 2]: lần lượt lấy số nhỏ hơn ở đầu mỗi bên (0, 0, 1, 1, 2, 5).
Kết quả cuối cùng: [0, 0, 1, 1, 2, 5]





# Viết mã chạy được chương trình
using System;

class Program
{
    static void Main()
    {
        int[] nums = { 5, 1, 1, 2, 0, 0 };
        Console.WriteLine("Mang ban dau: " + string.Join(", ", nums));

        SortArray(nums);

        Console.WriteLine("Mang sau khi sap xep: " + string.Join(", ", nums));
    }

    public static int[] SortArray(int[] nums)
    {
        if (nums.Length <= 1) return nums;
        MergeSort(nums, 0, nums.Length - 1);
        return nums;
    }

    static void MergeSort(int[] nums, int left, int right)
    {
        if (left >= right) return;

        int mid = left + (right - left) / 2;
        MergeSort(nums, left, mid);
        MergeSort(nums, mid + 1, right);
        Merge(nums, left, mid, right);
    }

    static void Merge(int[] nums, int left, int mid, int right)
    {
        int[] temp = new int[right - left + 1];
        int i = left;
        int j = mid + 1;
        int k = 0;

        while (i <= mid && j <= right)
        {
            if (nums[i] <= nums[j])
                temp[k++] = nums[i++];
            else
                temp[k++] = nums[j++];
        }

        while (i <= mid)
            temp[k++] = nums[i++];

        while (j <= right)
            temp[k++] = nums[j++];

        for (int p = 0; p < temp.Length; p++)
            nums[left + p] = temp[p];
    }
}