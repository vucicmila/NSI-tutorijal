import { Navigate } from "react-router-dom";

function ProtectedRoute({ ulogovaniBibliotekar, children }) {
  if (!ulogovaniBibliotekar) {
    return <Navigate to="/" replace />;
  }

  return children;
}

export default ProtectedRoute;
