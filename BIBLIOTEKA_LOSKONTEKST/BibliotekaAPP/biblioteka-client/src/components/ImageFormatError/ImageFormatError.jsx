import "./ImageFormatError.css";

function ImageFormatError({ message, onClose }) {
  if (!message) return null;

  return (
    <div className="imageformat-overlay" onClick={onClose}>
      <div className="imageformat" onClick={e => e.stopPropagation()}>
        <button className="imageformat-close" onClick={onClose}>×</button>
        <h2>Greška</h2>
        <p>{message}</p>
      </div>
    </div>
  );
}

export default ImageFormatError;
