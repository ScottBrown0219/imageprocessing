import React, { useState } from 'react';
import axios from 'axios';
import './App.css';

function App() {
    const [selectedImage, setSelectedImage] = useState(null);
    const [processedImage, setProcessedImage] = useState(null);

    const handleImageChange = (event) => {
        setSelectedImage(event.target.files[0]);
        setProcessedImage(null); // Clear the previous processed image
    };

    const handleUpload = async () => {
        if (!selectedImage) {
            alert("Please select an image.");
            return;
        }

        const formData = new FormData();
        formData.append('image', selectedImage);

        try {
            const response = await axios.post('http://localhost:7279/image/upload', formData, {
                headers: {
                    'Content-Type': 'multipart/form-data'
                },
                responseType: 'blob' // Important for receiving image data
            });

            // Create a URL for the processed image
            const imageURL = URL.createObjectURL(response.data);
            setProcessedImage(imageURL);

        } catch (error) {
            console.error("Error uploading image:", error);
            alert("Error uploading image.");
        }
    };

    return (
        <div className="App">
            <h1>Image Processor</h1>
            <input type="file" onChange={handleImageChange} />
            <button onClick={handleUpload} disabled={!selectedImage}>Upload and Process</button>
            {selectedImage && (
                <div>
                    <h2>selected Image</h2>
                    <img src={selectedImage} alt="selected"/>
                </div>
            )}
            

            {processedImage && (
                <div>
                    <h2>Processed Image</h2>
                    <img src={processedImage} alt="Processed"/>
                </div>
            )}
        </div>
    );
}

export default App;