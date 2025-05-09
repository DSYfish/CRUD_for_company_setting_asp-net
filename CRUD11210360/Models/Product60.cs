using System.ComponentModel;

namespace CRUD11210360.Models
{
    public class Product60
    {
        [DisplayName("Id")]
        public int Id { get; set; }
        [DisplayName("貨品編號")]
        public string pNum {  get; set; }
        [DisplayName("貨品名稱")]
        public string pName { get; set; }
        [DisplayName("進貨價格")]
        public int pInprice {  get; set; }
        [DisplayName("售價")]
        public int pPrice {  get; set; }
        [DisplayName("存貨數量")]
        public int pStore {  get; set; }
        [DisplayName("圖檔")]
        public string pImg {  get; set; }
    }
}
