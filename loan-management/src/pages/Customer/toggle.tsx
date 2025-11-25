import React, { useState } from "react";

const ToggleText: React.FC = () => {
  const [iscount, setIsCount] = useState(false);

  const handleToggle = () => {
    setIsCount((prev) => !prev);
  };

  return (
    <>
      <button onClick={handleToggle}>
        {iscount ? "Hide Text" : "Show Text"}
      </button>

      <p>text</p>
      </>
  );
  
};

export default ToggleText;