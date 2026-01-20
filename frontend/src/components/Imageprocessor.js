import React, { useState } from 'react';
import axios from 'axios';
import { CloudUpload } from "@mui/material";

function Imageprocessor() {
    const [selectedImage, setSelectedImage] = useState(null);
    const [processedImage, setProcessedImage] = useState(null);
    const [imagePreview, setImagePreview] = useState(null);

    const handleImageChange = (event) => {
        const file = event.target.files[0];
        setSelectedImage(file);
        setProcessedImage(null); // Clear the previous processed image

        // Create a URL for the selected image to display it
        const imagePreviewURL = URL.createObjectURL(file);
        setImagePreview(imagePreviewURL);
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
            <div>
                <h1>Image Processor</h1>
                
                <input type="file" onChange={handleImageChange} />
                <button onClick={handleUpload} disabled={!selectedImage}>Upload and Process</button>
            </div>
            <div className='show'>
                {imagePreview && (
                    <div>
                        <h2>Selected Image</h2>
                        <img src={imagePreview} alt="Selected" />
                    </div>
                )}

                {processedImage && (
                    <div>
                        <h2>Processed Image</h2>
                        <img src={processedImage} alt="Processed" />
                    </div>
                )}
            </div>



        </div>
    );
}

export default Imageprocessor;