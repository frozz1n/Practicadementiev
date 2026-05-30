const apiUrl = `${window.location.origin}/api/orders`;
const ordersBody = document.getElementById("ordersBody");
const message = document.getElementById("message");

const statusOptions = [
  "New",
  "Confirmed",
  "Packed",
  "Shipped",
  "Delivered",
  "Cancelled"
];

function showMessage(text, isError = false) {
  message.textContent = text;
  message.classList.toggle("error", isError);
}

function clearForm() {
  document.getElementById("customerName").value = "";
  document.getElementById("customerPhone").value = "";
  document.getElementById("itemsDescription").value = "";
  document.getElementById("totalAmount").value = "";
  document.getElementById("deliveryAddress").value = "";
}

async function loadOrders() {
  const response = await fetch(apiUrl);
  if (!response.ok) {
    showMessage("Не удалось загрузить заказы", true);
    return;
  }

  const orders = await response.json();
  ordersBody.innerHTML = "";

  orders.forEach((order) => {
    const row = document.createElement("tr");
    row.innerHTML = `
      <td>${order.customerName}</td>
      <td>${order.customerPhone}</td>
      <td>${order.itemsDescription}</td>
      <td>${order.totalAmount} ₽</td>
      <td>
        <select id="status-${order.id}">
          ${statusOptions.map((s) => `<option value="${s}" ${s === order.status ? "selected" : ""}>${s}</option>`).join("")}
        </select>
      </td>
      <td class="actions">
        <button class="secondary" onclick="changeStatus('${order.id}')">Сохранить статус</button>
        <button class="danger" onclick="deleteOrder('${order.id}')">Удалить</button>
      </td>
    `;
    ordersBody.appendChild(row);
  });
}

async function createOrder() {
  const order = {
    customerName: document.getElementById("customerName").value.trim(),
    customerPhone: document.getElementById("customerPhone").value.trim(),
    itemsDescription: document.getElementById("itemsDescription").value.trim(),
    totalAmount: Number(document.getElementById("totalAmount").value),
    deliveryAddress: document.getElementById("deliveryAddress").value.trim()
  };

  const response = await fetch(apiUrl, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(order)
  });

  if (!response.ok) {
    showMessage("Не удалось добавить заказ. Проверьте, что API запущен.", true);
    return;
  }

  clearForm();
  showMessage("Заказ успешно добавлен");
  await loadOrders();
}

async function changeStatus(id) {
  const select = document.getElementById(`status-${id}`);
  const response = await fetch(`${apiUrl}/${id}/status`, {
    method: "PUT",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ status: select.value })
  });

  if (!response.ok) {
    showMessage("Не удалось изменить статус", true);
    return;
  }

  showMessage("Статус заказа обновлён");
  await loadOrders();
}

async function deleteOrder(id) {
  const response = await fetch(`${apiUrl}/${id}`, { method: "DELETE" });
  if (!response.ok) {
    showMessage("Не удалось удалить заказ", true);
    return;
  }

  showMessage("Заказ удалён");
  await loadOrders();
}

document.getElementById("addBtn").addEventListener("click", createOrder);
loadOrders();
