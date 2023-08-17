/**
 * Deletes "Live Photo" short movie files that travel with Apple photos
 */

const path = require("path");
const fs = require("fs");
const { getBase, getStats } = require("./family-photo-utils.js");

const deleteDowngradeVideos = async (folder = ".") => {
  const allFiles = await fs.promises.readdir(folder);
  if (!allFiles.length) {
    console.log("No files!");
    return;
  }

  const videoFiles = allFiles.filter((f) => {
    fname = f.toLowerCase();
    return (
      fname.endsWith(".mov") ||
      fname.endsWith(".mkv") ||
      fname.endsWith(".mp4") ||
      fname.endsWith(".m4v") ||
      fname.endsWith(".avi")
    );
  });
  if (!allFiles.length) {
    console.log("No videos found!");
    return;
  }

  const allSiblings = videoFiles.reduce((result, curr) => {
    const currentBase = getBase(curr);
    if (!result.includes(currentBase)) {
      result.push(currentBase);
    }
    return result;
  }, []);

  // console.log("all silblings", allSiblings);

  const fileStats = await getStats(folder, videoFiles);

  for (let baseFile of allSiblings) {
    const siblings = videoFiles.filter((vf) => getBase(vf) === baseFile);

    if (siblings.length > 1) {
      // find the best sibling
      const bestSibling = siblings.reduce((best, current) => {
        if (!best) {
          return current;
        }
        if (
          fileStats[best].size < fileStats[current].size &&
          fileStats[best].ctime > fileStats[current].ctime
        ) {
          return best;
        } else if (
          fileStats[best].size > fileStats[current].size &&
          fileStats[best].ctime < fileStats[current].ctime
        ) {
          return current;
        } else {
          // console.log(`There is no best version for ${baseFile}`);
          return best;
        }
      }, "");

      // delete the rest
      const worstSiblings = siblings.filter((file) => file !== bestSibling);

      console.info(`For ${baseFile}, the best version is ${bestSibling}`);

      for (let ws of worstSiblings) {
        console.log(`Deleting ${ws}`);
        await fs.promises.unlink(ws);
      }
    }
  }

  console.log("Done!");
};

deleteDowngradeVideos();
