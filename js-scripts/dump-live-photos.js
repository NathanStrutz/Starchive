/**
 * Deletes "Live Photo" short movie files that travel with Apple photos
 */

const path = require("path");
const fs = require("fs");
const { getBase } = require("./family-photo-utils");

const deleteLivePhotos = async () => {
  const allFiles = await fs.promises.readdir(".");
  const movFiles = allFiles.filter((f) => f.toLowerCase().endsWith(".mov"));
  const notMovFiles = allFiles.filter((f) => !f.toLowerCase().endsWith(".mov"));

  if (!movFiles.length) {
    console.log(`No .MOV files detected here.`);
  }

  // Do the conversion
  for (let i = 0; i < movFiles.length; i++) {
    const file = movFiles[i];
    baseFile = getBase(file);

    if (notMovFiles.filter((af) => getBase(af) === baseFile).length > 0) {
      console.log(`Deleting the live photo junk file: ${file}`);
      await fs.promises.unlink(file);
    } else {
      console.log(`${file} is a movie we recorded on purpose`);
    }
  }
};

deleteLivePhotos();
