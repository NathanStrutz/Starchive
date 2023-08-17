/**
 * Invokes ImageMagick to convert HEIC files to equivalently-named jpg files in the given (or current) folder
 * After the conversion, this script does NOT delete the HEIC files, that's up to you.
 */

const path = require("path");
const fs = require("fs");
const util = require("node:util");
const exec = util.promisify(require("node:child_process").exec);
const { getBase } = require("./family-photo-utils");

const MAX_BATCH = 200;

const convertHeic = async (folder = ".") => {
  let allFiles = await fs.promises.readdir(folder);
  let heicFiles = allFiles.filter((v) => v.toLowerCase().endsWith(".heic"));
  console.log(allFiles);

  // Size down the files array into a bitesized chunk
  if (heicFiles.length > MAX_BATCH) {
    console.log(
      `This script only does ${MAX_BATCH} at a time in batches. Your results will be filtered.`
    );

    // Using a reduce because filter didn't give me access to the accumulating values array
    heicFiles = heicFiles.reduce((acc, file) => {
      if (
        acc.length < MAX_BATCH &&
        !allFiles.includes(getBase(file) + ".jpg")
      ) {
        acc.push(file);
      }
      return acc;
    }, []);
  }

  // Do the conversion
  for (let i = 0; i < heicFiles.length; i++) {
    const fileHeic = heicFiles[i];
    const pathToHeic = path.join(folder, fileHeic);

    const fileJpeg = jpegFilename(fileHeic);
    const pathToJpeg = path.join(folder, fileJpeg);

    const scriptLine = `magick ${pathToHeic} -quality 75% ${pathToJpeg}`;

    // Execute ImageMagick
    let { err } = await exec(scriptLine);
    if (err) {
      console.error(`Error converting ${fileHeic}`);
      console.error(err);
    } else {
      console.info(`Successfully converted ${fileHeic} --> ${fileJpeg}`);
    }
  }

  // Final output (because of async, actually comes out close to the top)
  if (heicFiles.length) {
    console.log("Spun child processes. Running...");
  } else {
    console.warn("No files were found.");
  }
};

convertHeic(".");

const jpegFilename = (heicFilename) => getBase(heicFilename) + ".jpg";
