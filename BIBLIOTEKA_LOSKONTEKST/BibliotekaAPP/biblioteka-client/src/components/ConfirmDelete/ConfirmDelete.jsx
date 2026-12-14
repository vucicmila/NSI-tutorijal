import "./ConfirmDelete.css";

function ConfirmDelete({ message, onConfirm, onCancel }) {
  

  return (
    <div className="imageformat-overlay" onClick={onCancel}>
      <div className="imageformat" onClick={e => e.stopPropagation()}>
        <h2>Potvrda</h2>
        <p>{message}</p>

        <div className="confirm-actions">
          <button data-testid="confirm-delete-yes" className="confirm-btn confirm" onClick={onConfirm}>
            Da
          </button>
          <button data-testid="confirm-delete-no" className="confirm-btn cancel" onClick={onCancel}>
            Ne
          </button>
        </div>
      </div>
    </div>
  );
}

export default ConfirmDelete;
