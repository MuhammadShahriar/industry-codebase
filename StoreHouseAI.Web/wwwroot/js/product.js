
let productTable;
let products;
$(document).ready(async function () {
    await loadProductData();
    loadProductDataTable();
});

async function loadProductData() {
    try {
        products = await ajax.get('/Product/GetProducts');
        console.log(products)
    } catch (error) {
        console.error('Failed to load users:', error);
    }
}

async function loadProductDataTable() {
    await loadProductsTable("productId", products);
}