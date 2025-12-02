using CoursesMongoDb.Models;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace CoursesMongoDb.Data
{
    public class MongoCRUD
    {
        private IMongoDatabase db;


        public MongoCRUD(string database)
        {
            var client = new MongoClient();
            db = client.GetDatabase(database);
        }

        // ADD
        public async Task<Courses> AddCourse(string collectionToUse, Courses course)
        {
            var collection = db.GetCollection<Courses>(collectionToUse);
            await collection.InsertOneAsync(course);
            return course;
        }

        //GET ALL
        public async Task<List<Courses>> GetAllCourses(string CollectionToUse)
        {
            var collection = db.GetCollection<Courses>(CollectionToUse);
            var courses = await collection.AsQueryable().ToListAsync();
            return courses;
        }

        //GET BY ID
        public async Task<Courses> GetCourse(string CollectionToUse, string id)
        {
            var collection = db.GetCollection<Courses>(CollectionToUse);
            var course = await collection.Find(x => x.Id == id).FirstOrDefaultAsync();
            return course;
        }

        //UPDATE
        public async Task<Courses> UpdateCourse(string CollectionToUse, string id, Courses updatedCourse)
        {
            var collection = db.GetCollection<Courses>(CollectionToUse);

            updatedCourse.Id = id;

            var result = await collection.ReplaceOneAsync(x => x.Id == id, updatedCourse);

            if (result.MatchedCount == 0)
            {
                return null;
            }
            return updatedCourse;
        }

        //DELETE
        public async Task<string> DeleteCourse(string CollectionToUse, string id)
        {
            var collection = db.GetCollection<Courses>(CollectionToUse);
            await collection.DeleteOneAsync(x => x.Id == id);
            return "Course was deleted...";
        }


    }
}
