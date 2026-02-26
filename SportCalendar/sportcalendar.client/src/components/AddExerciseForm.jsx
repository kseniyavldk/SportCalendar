import React, { useEffect, useState } from "react";

export default function AddExerciseForm({ date, activityTypes, onAdded }) {
  const [type, setType] = useState("");
  const [value, setValue] = useState("");

  useEffect(() => {
    if (activityTypes.length > 0) {
      setType(activityTypes[0].id);
    }
  }, [activityTypes]);

  const handleSubmit = async (e) => {
    e.preventDefault();

    const formatDate = (d) => {
      return (
        d.getFullYear() +
        "-" +
        String(d.getMonth() + 1).padStart(2, "0") +
        "-" +
        String(d.getDate()).padStart(2, "0")
      );
    };

    const payload = {
      Date: formatDate(date),
      activityTypeId: Number(type),
      value: Number(value),
    };

    try {
      const res = await fetch("https://localhost:7103/api/exercises", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(payload),
      });

      if (!res.ok) throw new Error("Failed to add exercise");

      setValue("");
      onAdded();
    } catch (err) {
      console.error(err);
      alert("Error adding exercise");
    }
  };

  return (
    <form onSubmit={handleSubmit} style={{ marginTop: "20px" }}>
      <select value={type} onChange={(e) => setType(e.target.value)}>
        {activityTypes.map((a) => (
          <option key={a.id} value={a.id}>
            {a.name} ({a.unit})
          </option>
        ))}
      </select>

      <input
        type="number"
        value={value}
        onChange={(e) => setValue(e.target.value)}
        placeholder="Value"
        required
        style={{ marginLeft: "10px" }}
      />

      <button type="submit" style={{ marginLeft: "10px" }}>
        Add Exercise
      </button>
    </form>
  );
}
