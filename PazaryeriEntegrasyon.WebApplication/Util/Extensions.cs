using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PazaryeriEntegrasyon.WebApplication.Models;
using Korgun.Model;
using PazaryeriEntegrasyon.WebApplication.Data.Constants;

namespace PazaryeriEntegrasyon.WebApplication.Util
{
    public static class Extensions
    {

        /// Traverses an object hierarchy and return a flattened list of elements
        /// based on a predicate.
        /// 
        /// TSource: The type of object in your collection.</typeparam>
        /// source: The collection of your topmost TSource objects.</param>
        /// selectorFunction: A predicate for choosing the objects you want.
        /// getChildrenFunction: A function that fetches the child collection from an object.
        /// returns: A flattened list of objects which meet the criteria in selectorFunction.
        public static IEnumerable<TSource> Map<TSource>(
          this IEnumerable<TSource> source,
          Func<TSource, bool> selectorFunction,
          Func<TSource, IEnumerable<TSource>> getChildrenFunction)
        {
            // Add what we have to the stack
            var flattenedList = source.Where(selectorFunction);

            // Go through the input enumerable looking for children,
            // and add those if we have them
            foreach (TSource element in source)
            {
                flattenedList = flattenedList.Concat(
                  getChildrenFunction(element).Map(selectorFunction,
                                                   getChildrenFunction)
                );
            }
            return flattenedList;
        }

        public static bool ContainsAll(this string str, params string[] values)
        {
            return
                !string.IsNullOrEmpty(str) &&
                values != null &&
                values
                    .Where(x => !string.IsNullOrEmpty(x))
                    .All(v => str.Contains(v, StringComparison.OrdinalIgnoreCase));
        }


        /// <summary>
        /// DateStamp almak için kullanılır.
        /// </summary>
        /// <param name="input"></param>
        /// <returns>Unix time in miliseconds.</returns>
        public static long ToUnixTime(this DateTime input)
        {
            return (long)input.Subtract(new DateTime(1970, 1, 1)).TotalMilliseconds;
        }

        public static TimeSpan ToTimeSpan(this long input)
        {
            return TimeSpan.FromMilliseconds(input);
        }

        // Depth-first traversal, recursive
        public static IEnumerable<T> Flatten<T>(
                this IEnumerable<T> source,
                Func<T, IEnumerable<T>> childrenSelector)
        {
            foreach (var item in source)
            {
                yield return item;
                foreach (var child in childrenSelector(item).Flatten(childrenSelector))
                {
                    yield return child;
                }
            }
        }

        /// <summary>
        /// Listeyi parçalara ayırmak için kullanılır
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="item">Liste</param>
        /// <param name="nSize">Parça boyutları</param>
        /// <returns></returns>
        public static IEnumerable<List<T>> SplitList<T>(this List<T> item, int nSize = 100)
        {
            for (int i = 0; i < item.Count; i += nSize)
            {
                yield return item.GetRange(i, Math.Min(nSize, item.Count - i));
            }
        }

        public static void GetProductsToPublishQuery(this IQueryable<ProductVariant> products, KorgunOzelKod columnToCheck, string flagValue)
        {
            if (columnToCheck == KorgunOzelKod.OzelKod1)
                products = products.Where(o => o.OzKod1 == flagValue);

            else if (columnToCheck == KorgunOzelKod.OzelKod2)
                products = products.Where(o => o.OzKod2 == flagValue);

            else if (columnToCheck == KorgunOzelKod.OzelKod3)
                products = products.Where(o => o.OzKod3 == flagValue);

            else if (columnToCheck == KorgunOzelKod.OzelKod4)
                products = products.Where(o => o.OzKod4 == flagValue);

            else if (columnToCheck == KorgunOzelKod.OzelKod5)
                products = products.Where(o => o.OzKod5 == flagValue);

            else if (columnToCheck == KorgunOzelKod.OzelKod6)
                products = products.Where(o => o.OzKod6 == flagValue);

            else if (columnToCheck == KorgunOzelKod.OzelKod7)
                products = products.Where(o => o.OzKod7 == flagValue);

            else if (columnToCheck == KorgunOzelKod.OzelKod8)
                products = products.Where(o => o.OzKod8 == flagValue);

            else if (columnToCheck == KorgunOzelKod.OzelKod9)
                products = products.Where(o => o.OzKod9 == flagValue);

            else if (columnToCheck == KorgunOzelKod.OzelKod10)
                products = products.Where(o => o.OzKod10 == flagValue);

            else if (columnToCheck == KorgunOzelKod.OzelKod11)
                products = products.Where(o => o.OzKod11 == flagValue);

            else if (columnToCheck == KorgunOzelKod.OzelKod12)
                products = products.Where(o => o.OzKod12 == flagValue);

            else if (columnToCheck == KorgunOzelKod.OzelKod13)
                products = products.Where(o => o.OzKod13 == flagValue);

            else if (columnToCheck == KorgunOzelKod.OzelKod14)
                products = products.Where(o => o.OzKod14 == flagValue);

            else if (columnToCheck == KorgunOzelKod.OzelKod15)
                products = products.Where(o => o.OzKod15 == flagValue);

            else if (columnToCheck == KorgunOzelKod.OzelKod16)
                products = products.Where(o => o.OzKod16 == flagValue);

            else if (columnToCheck == KorgunOzelKod.OzelKod17)
                products = products.Where(o => o.OzKod17 == flagValue);

            else if (columnToCheck == KorgunOzelKod.OzelKod18)
                products = products.Where(o => o.OzKod18 == flagValue);

            else if (columnToCheck == KorgunOzelKod.OzelKod19)
                products = products.Where(o => o.OzKod19 == flagValue);

            else if (columnToCheck == KorgunOzelKod.OzelKod20)
                products = products.Where(o => o.OzKod20 == flagValue);
        }

        /// <summary>
        /// Publish edilmesi gereken ürünler listesini seçer.
        /// </summary>
        /// <param name="productVariants">Ürün varyant listesi</param>
        /// <param name="deciderColumn">Karar için kullanılacak özel kod sütunu</param>
        /// <param name="deciderValue">Karar için kullanılacak özel kod değeri</param>
        /// <returns></returns>
        public static List<ProductVariant> GetProductsToPublish(this List<ProductVariant> productVariants, KorgunOzelKod deciderColumn, string deciderValue)
        {
            if (productVariants == null)
                throw new ArgumentNullException();

            if (deciderColumn == KorgunOzelKod.OzelKod1)
            {
                return productVariants.Where(o => o.OzKod1 == deciderValue).ToList();
            }

            else if (deciderColumn == KorgunOzelKod.OzelKod2)
            {
                return productVariants.Where(o => o.OzKod2 == deciderValue).ToList();
            }

            else if (deciderColumn == KorgunOzelKod.OzelKod3)
            {
                return productVariants.Where(o => o.OzKod3 == deciderValue).ToList();
            }

            else if (deciderColumn == KorgunOzelKod.OzelKod4)
            {
                return productVariants.Where(o => o.OzKod4 == deciderValue).ToList();
            }

            else if (deciderColumn == KorgunOzelKod.OzelKod5)
            {
                return productVariants.Where(o => o.OzKod5 == deciderValue).ToList();
            }

            else if (deciderColumn == KorgunOzelKod.OzelKod6)
            {
                return productVariants.Where(o => o.OzKod6 == deciderValue).ToList();
            }

            else if (deciderColumn == KorgunOzelKod.OzelKod7)
            {
                return productVariants.Where(o => o.OzKod7 == deciderValue).ToList();
            }

            else if (deciderColumn == KorgunOzelKod.OzelKod8)
            {
                return productVariants.Where(o => o.OzKod8 == deciderValue).ToList();
            }

            else if (deciderColumn == KorgunOzelKod.OzelKod9)
            {
                return productVariants.Where(o => o.OzKod9 == deciderValue).ToList();
            }

            else if (deciderColumn == KorgunOzelKod.OzelKod10)
            {
                return productVariants.Where(o => o.OzKod10 == deciderValue).ToList();
            }

            else if (deciderColumn == KorgunOzelKod.OzelKod11)
            {
                return productVariants.Where(o => o.OzKod11 == deciderValue).ToList();
            }

            else if (deciderColumn == KorgunOzelKod.OzelKod12)
            {
                return productVariants.Where(o => o.OzKod12 == deciderValue).ToList();
            }

            else if (deciderColumn == KorgunOzelKod.OzelKod13)
            {
                return productVariants.Where(o => o.OzKod13 == deciderValue).ToList();
            }

            else if (deciderColumn == KorgunOzelKod.OzelKod14)
            {
                return productVariants.Where(o => o.OzKod14 == deciderValue).ToList();
            }

            else if (deciderColumn == KorgunOzelKod.OzelKod15)
            {
                return productVariants.Where(o => o.OzKod15 == deciderValue).ToList();
            }

            else if (deciderColumn == KorgunOzelKod.OzelKod16)
            {
                return productVariants.Where(o => o.OzKod16 == deciderValue).ToList();
            }

            else if (deciderColumn == KorgunOzelKod.OzelKod17)
            {
                return productVariants.Where(o => o.OzKod17 == deciderValue).ToList();
            }

            else if (deciderColumn == KorgunOzelKod.OzelKod18)
            {
                return productVariants.Where(o => o.OzKod18 == deciderValue).ToList();
            }

            else if (deciderColumn == KorgunOzelKod.OzelKod19)
            {
                return productVariants.Where(o => o.OzKod19 == deciderValue).ToList();
            }

            else if (deciderColumn == KorgunOzelKod.OzelKod20)
            {
                return productVariants.Where(o => o.OzKod20 == deciderValue).ToList();
            }

            throw new Exception("Unknown OzelKod");
        }
    }
}
