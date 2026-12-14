import axios from "axios";

const api = axios.create({
  baseURL: "http://localhost:5016", // URL backend-a
});

export default api;
